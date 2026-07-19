namespace WhyHub.Application.Users.Dtos;

public sealed record UserActivityDto(
    Guid Id,
    string EventType,
    string Description,
    DateTimeOffset OccurredAt);
