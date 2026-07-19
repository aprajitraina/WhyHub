namespace WhyHub.Application.Auth.Commands.RefreshToken;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Auth.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;

public sealed record RefreshTokenCommand(string RefreshToken, string? DeviceInfo) : IRequest<AuthTokensDto>, ITransactionalRequest;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

internal sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthTokensDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthTokenFactory _authTokenFactory;

    public RefreshTokenCommandHandler(
        IApplicationDbContext dbContext,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider,
        AuthTokenFactory authTokenFactory)
    {
        _dbContext = dbContext;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
        _authTokenFactory = authTokenFactory;
    }

    public async Task<AuthTokensDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var utcNow = _dateTimeProvider.UtcNow;
        var tokenHash = _tokenHasher.Hash(request.RefreshToken);

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        if (storedToken is null)
        {
            throw new UnauthorizedAppException("Invalid refresh token.");
        }

        if (!storedToken.IsActive(utcNow))
        {
            await _authTokenFactory.RevokeAllUserRefreshTokensAsync(storedToken.UserId, cancellationToken);
            throw new UnauthorizedAppException("Refresh token reuse detected. All sessions have been revoked.");
        }

        storedToken.Revoke(utcNow);

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == storedToken.UserId, cancellationToken);

        if (user is null || !user.EmailVerified)
        {
            throw new UnauthorizedAppException("Invalid refresh token.");
        }

        return await _authTokenFactory.IssueTokensAsync(user, request.DeviceInfo, cancellationToken);
    }
}
