namespace WhyHub.Application.Notes.Queries.ListNoteVersions;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListNoteVersionsQuery(Guid SpaceId, Guid NoteId) : IRequest<IReadOnlyList<NoteVersionDto>>;

public sealed class ListNoteVersionsQueryValidator : AbstractValidator<ListNoteVersionsQuery>
{
    public ListNoteVersionsQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.NoteId).NotEmpty();
    }
}

internal sealed class ListNoteVersionsQueryHandler : IRequestHandler<ListNoteVersionsQuery, IReadOnlyList<NoteVersionDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListNoteVersionsQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<NoteVersionDto>> Handle(ListNoteVersionsQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        await NoteGuard.GetActiveNoteAsync(_dbContext, request.SpaceId, request.NoteId, cancellationToken);

        var rows = await (
            from version in _dbContext.NoteVersions
                .Where(item => item.NoteId == request.NoteId)
                .OrderByDescending(item => item.VersionNumber)
            join user in _dbContext.Users on version.EditedBy equals user.Id
            select new { version, user })
            .ToListAsync(cancellationToken);

        return rows.Select(row => NoteMapper.ToVersionDto(row.version, row.user)).ToList();
    }
}
