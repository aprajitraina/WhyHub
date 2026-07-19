namespace WhyHub.Application.Auth.Common;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Dtos;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Auth;
using WhyHub.Domain.Users;

internal sealed class AuthTokenFactory
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ISecureTokenGenerator _tokenGenerator;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthSettings _authSettings;

    public AuthTokenFactory(
        IApplicationDbContext dbContext,
        IJwtTokenService jwtTokenService,
        ISecureTokenGenerator tokenGenerator,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _jwtTokenService = jwtTokenService;
        _tokenGenerator = tokenGenerator;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
        _authSettings = authSettings.Value;
    }

    public async Task<AuthTokensDto> IssueTokensAsync(User user, string? deviceInfo, CancellationToken cancellationToken)
    {
        var utcNow = _dateTimeProvider.UtcNow;
        var accessTokenExpiresAt = utcNow.AddMinutes(_authSettings.AccessTokenMinutes);
        var refreshTokenExpiresAt = utcNow.AddDays(_authSettings.RefreshTokenDays);

        var refreshTokenValue = _tokenGenerator.GenerateRefreshToken();
        var refreshTokenHash = _tokenHasher.Hash(refreshTokenValue);

        var refreshToken = RefreshToken.Create(
            Guid.NewGuid(),
            user.Id,
            refreshTokenHash,
            refreshTokenExpiresAt,
            deviceInfo);

        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AuthTokensDto(
            _jwtTokenService.CreateAccessToken(user, refreshToken.Id),
            refreshTokenValue,
            refreshToken.Id,
            accessTokenExpiresAt,
            refreshTokenExpiresAt);
    }

    public async Task RevokeAllUserRefreshTokensAsync(Guid userId, CancellationToken cancellationToken)
    {
        var utcNow = _dateTimeProvider.UtcNow;
        var activeTokens = await _dbContext.RefreshTokens
            .Where(token => token.UserId == userId && token.RevokedAt == null && token.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.Revoke(utcNow);
        }
    }
}
