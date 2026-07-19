namespace WhyHub.Application.Tasks.Dtos;

using WhyHub.Domain.Tasks;

public sealed record CreateTaskRequestDto(
    string Title,
    string? Description,
    TaskStatus Status = TaskStatus.Todo,
    TaskPriority Priority = TaskPriority.None,
    Guid? AssigneeId = null,
    DateOnly? DueDate = null);

public sealed record UpdateTaskRequestDto(
    string Title,
    string? Description,
    TaskStatus Status,
    TaskPriority Priority,
    Guid? AssigneeId,
    DateOnly? DueDate,
    int SortOrder);

public sealed record MoveTaskRequestDto(TaskStatus Status, int SortOrder);
