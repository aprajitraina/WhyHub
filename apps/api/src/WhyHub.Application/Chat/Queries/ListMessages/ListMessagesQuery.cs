namespace WhyHub.Application.Chat.Queries.ListMessages;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Chat.Common;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListMessagesQuery(Guid SpaceId, int Page = 1, int PageSize = 50) : IRequest<PagedResult<MessageDto>>;

public sealed class ListMessagesQueryValidator : AbstractValidator<ListMessagesQuery>
{
    public ListMessagesQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListMessagesQueryHandler : IRequestHandler<ListMessagesQuery, PagedResult<MessageDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListMessagesQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<PagedResult<MessageDto>> Handle(ListMessagesQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var query = _dbContext.Messages
            .Where(message => message.SpaceId == request.SpaceId)
            .OrderByDescending(message => message.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await (
            from message in query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
            join user in _dbContext.Users on message.SenderId equals user.Id
            select new { message, user })
            .ToListAsync(cancellationToken);

        var items = rows
            .Select(row => MessageMapper.ToDto(row.message, row.user))
            .Reverse()
            .ToList();

        return new PagedResult<MessageDto>(items, request.Page, request.PageSize, totalCount);
    }
}
