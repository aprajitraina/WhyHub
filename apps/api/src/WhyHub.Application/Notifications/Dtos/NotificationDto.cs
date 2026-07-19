namespace WhyHub.Application.Notifications.Dtos;

public sealed record NotificationDto(
    Guid Id,
    string Type,
    string Title,
    string Message,
    string? ActionUrl,
    Guid? SpaceId,
    string? ResourceType,
    Guid? ResourceId,
    bool IsRead,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ReadAt);

public sealed record UnreadNotificationCountDto(int Count);
