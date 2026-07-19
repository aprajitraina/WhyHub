namespace WhyHub.Application.Users.Dtos;

public sealed record UserProfileDto(
    Guid Id,
    string Email,
    string DisplayName,
    string? Bio,
    string? AvatarUrl,
    string TimeZoneId,
    string Locale,
    bool EmailVerified,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
