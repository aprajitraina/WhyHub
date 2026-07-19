namespace WhyHub.Application.Users.Queries.ListUserActivity;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;

public sealed record ListUserActivityQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<UserActivityDto>>;

public sealed class ListUserActivityQueryValidator : AbstractValidator<ListUserActivityQuery>
{
    public ListUserActivityQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListUserActivityQueryHandler : IRequestHandler<ListUserActivityQuery, PagedResult<UserActivityDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ListUserActivityQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResult<UserActivityDto>> Handle(ListUserActivityQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var query = _dbContext.UserActivityEvents
            .Where(activity => activity.UserId == userId)
            .OrderByDescending(activity => activity.OccurredAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(activity => new UserActivityDto(
                activity.Id,
                activity.EventType,
                activity.Description,
                activity.OccurredAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<UserActivityDto>(items, request.Page, request.PageSize, totalCount);
    }
}
