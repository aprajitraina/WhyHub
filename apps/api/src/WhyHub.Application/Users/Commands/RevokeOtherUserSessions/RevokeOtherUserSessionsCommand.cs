namespace WhyHub.Application.Users.Commands.RevokeOtherUserSessions;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;

public sealed record RevokeOtherUserSessionsCommand : IRequest<int>, ITransactionalRequest;

internal sealed class RevokeOtherUserSessionsCommandHandler : IRequestHandler<RevokeOtherUserSessionsCommand, int>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUserActivityRecorder _activityRecorder;

    public RevokeOtherUserSessionsCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider,
        IUserActivityRecorder activityRecorder)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
        _activityRecorder = activityRecorder;
    }

    public async Task<int> Handle(RevokeOtherUserSessionsCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var currentSessionId = _currentUserService.SessionId;
        var utcNow = _dateTimeProvider.UtcNow;

        var sessions = await _dbContext.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAt == null && token.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);

        var revokedCount = 0;

        foreach (var session in sessions)
        {
            if (currentSessionId.HasValue && session.Id == currentSessionId.Value)
            {
                continue;
            }

            session.Revoke(utcNow);
            revokedCount++;
        }

        if (revokedCount > 0)
        {
            _activityRecorder.Record(
                userId,
                UserActivityTypes.SessionRevoked,
                $"{revokedCount} other session(s) were revoked.");
        }

        return revokedCount;
    }
}
