namespace WhyHub.Application.Users.Commands.RevokeUserSession;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;

public sealed record RevokeUserSessionCommand(Guid SessionId) : IRequest, ITransactionalRequest;

public sealed class RevokeUserSessionCommandValidator : AbstractValidator<RevokeUserSessionCommand>
{
    public RevokeUserSessionCommandValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
    }
}

internal sealed class RevokeUserSessionCommandHandler : IRequestHandler<RevokeUserSessionCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUserActivityRecorder _activityRecorder;

    public RevokeUserSessionCommandHandler(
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

    public async Task Handle(RevokeUserSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var utcNow = _dateTimeProvider.UtcNow;

        var session = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(
                token => token.Id == request.SessionId && token.UserId == userId,
                cancellationToken);

        if (session is null)
        {
            throw new NotFoundAppException("Session was not found.");
        }

        if (session.IsActive(utcNow))
        {
            session.Revoke(utcNow);
            _activityRecorder.Record(userId, UserActivityTypes.SessionRevoked, "A session was revoked.");
        }
    }
}
