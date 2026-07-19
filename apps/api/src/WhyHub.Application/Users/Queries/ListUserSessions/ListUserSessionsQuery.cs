namespace WhyHub.Application.Users.Queries.ListUserSessions;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;

public sealed record ListUserSessionsQuery : IRequest<IReadOnlyList<UserSessionDto>>;

internal sealed class ListUserSessionsQueryHandler : IRequestHandler<ListUserSessionsQuery, IReadOnlyList<UserSessionDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ListUserSessionsQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyList<UserSessionDto>> Handle(ListUserSessionsQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var utcNow = _dateTimeProvider.UtcNow;
        var currentSessionId = _currentUserService.SessionId;

        var sessions = await _dbContext.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAt == null && token.ExpiresAt > utcNow)
            .OrderByDescending(token => token.CreatedAt)
            .ToListAsync(cancellationToken);

        return sessions
            .Select(token => new UserSessionDto(
                token.Id,
                token.DeviceInfo,
                token.CreatedAt,
                token.ExpiresAt,
                currentSessionId.HasValue && token.Id == currentSessionId.Value))
            .ToList();
    }
}
