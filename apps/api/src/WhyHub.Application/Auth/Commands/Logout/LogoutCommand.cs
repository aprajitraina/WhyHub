namespace WhyHub.Application.Auth.Commands.Logout;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;

public sealed record LogoutCommand(string RefreshToken) : IRequest, ITransactionalRequest;

public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

internal sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;

    public LogoutCommandHandler(
        IApplicationDbContext dbContext,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId is null)
        {
            throw new UnauthorizedAppException("Authentication is required.");
        }

        var tokenHash = _tokenHasher.Hash(request.RefreshToken);
        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(
                token => token.TokenHash == tokenHash && token.UserId == _currentUserService.UserId,
                cancellationToken);

        if (storedToken is not null && storedToken.IsActive(_dateTimeProvider.UtcNow))
        {
            storedToken.Revoke(_dateTimeProvider.UtcNow);
        }
    }
}
