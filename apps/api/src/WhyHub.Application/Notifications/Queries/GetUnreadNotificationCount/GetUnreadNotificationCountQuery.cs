namespace WhyHub.Application.Notifications.Queries.GetUnreadNotificationCount;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notifications.Dtos;
using WhyHub.Application.Users.Common;

public sealed record GetUnreadNotificationCountQuery : IRequest<UnreadNotificationCountDto>;

internal sealed class GetUnreadNotificationCountQueryHandler
    : IRequestHandler<GetUnreadNotificationCountQuery, UnreadNotificationCountDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public GetUnreadNotificationCountQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<UnreadNotificationCountDto> Handle(
        GetUnreadNotificationCountQuery request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var count = await _dbContext.Notifications.CountAsync(
            notification => notification.UserId == userId && notification.ReadAt == null,
            cancellationToken);

        return new UnreadNotificationCountDto(count);
    }
}
