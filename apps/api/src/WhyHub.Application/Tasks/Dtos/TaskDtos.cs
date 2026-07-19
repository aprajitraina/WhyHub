namespace WhyHub.Application.Tasks.Dtos;

using WhyHub.Domain.Tasks;

public sealed record TaskDto(
    Guid Id,
    Guid SpaceId,
    string Title,
    string? Description,
    TaskStatus Status,
    TaskPriority Priority,
    Guid? AssigneeId,
    string? AssigneeDisplayName,
    Guid CreatedBy,
    string CreatedByDisplayName,
    DateOnly? DueDate,
    int SortOrder,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
