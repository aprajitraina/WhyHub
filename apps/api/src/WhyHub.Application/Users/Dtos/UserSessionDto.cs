namespace WhyHub.Application.Users.Dtos;

public sealed record UserSessionDto(
    Guid Id,
    string? DeviceInfo,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    bool IsCurrent);
