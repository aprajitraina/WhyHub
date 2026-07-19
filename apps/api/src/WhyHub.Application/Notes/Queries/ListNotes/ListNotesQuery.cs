namespace WhyHub.Application.Notes.Queries.ListNotes;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListNotesQuery(Guid SpaceId, int Page = 1, int PageSize = 50) : IRequest<PagedResult<NoteSummaryDto>>;

public sealed class ListNotesQueryValidator : AbstractValidator<ListNotesQuery>
{
    public ListNotesQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListNotesQueryHandler : IRequestHandler<ListNotesQuery, PagedResult<NoteSummaryDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListNotesQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<PagedResult<NoteSummaryDto>> Handle(ListNotesQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var query = _dbContext.Notes
            .Where(note => note.SpaceId == request.SpaceId && note.DeletedAt == null)
            .OrderByDescending(note => note.UpdatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await (
            from note in query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
            join user in _dbContext.Users on note.AuthorId equals user.Id
            select new { note, user })
            .ToListAsync(cancellationToken);

        var items = rows.Select(row => NoteMapper.ToSummaryDto(row.note, row.user)).ToList();
        return new PagedResult<NoteSummaryDto>(items, request.Page, request.PageSize, totalCount);
    }
}
