namespace WhyHub.Application.Notifications.Queries.ListNotifications;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Notifications.Dtos;
using WhyHub.Application.Users.Common;

public sealed record ListNotificationsQuery(int Page = 1, int PageSize = 20, bool UnreadOnly = false)
    : IRequest<PagedResult<NotificationDto>>;

public sealed class ListNotificationsQueryValidator : AbstractValidator<ListNotificationsQuery>
{
    public ListNotificationsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListNotificationsQueryHandler : IRequestHandler<ListNotificationsQuery, PagedResult<NotificationDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ListNotificationsQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResult<NotificationDto>> Handle(
        ListNotificationsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);

        var query = _dbContext.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == userId);

        if (request.UnreadOnly)
        {
            query = query.Where(notification => notification.ReadAt == null);
        }

        query = query.OrderByDescending(notification => notification.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(notification => new NotificationDto(
                notification.Id,
                notification.Type,
                notification.Title,
                notification.Message,
                notification.ActionUrl,
                notification.SpaceId,
                notification.ResourceType,
                notification.ResourceId,
                notification.ReadAt != null,
                notification.CreatedAt,
                notification.ReadAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<NotificationDto>(items, request.Page, request.PageSize, totalCount);
    }
}
