namespace WhyHub.Application.Auth.Dtos;

public sealed record AuthTokensDto(
    string AccessToken,
    string RefreshToken,
    Guid SessionId,
    DateTimeOffset AccessTokenExpiresAt,
    DateTimeOffset RefreshTokenExpiresAt);
