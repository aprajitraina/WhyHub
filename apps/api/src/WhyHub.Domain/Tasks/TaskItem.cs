namespace WhyHub.Domain.Tasks;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class TaskItem : Entity
{
    public const int MaxTitleLength = 200;

    public const int MaxDescriptionLength = 10_000;

    public Guid SpaceId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TaskStatus Status { get; private set; }

    public TaskPriority Priority { get; private set; }

    public Guid? AssigneeId { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateOnly? DueDate { get; private set; }

    public int SortOrder { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    private TaskItem()
    {
    }

    private TaskItem(
        Guid id,
        Guid spaceId,
        string title,
        string? description,
        TaskStatus status,
        TaskPriority priority,
        Guid? assigneeId,
        Guid createdBy,
        DateOnly? dueDate,
        int sortOrder)
        : base(id)
    {
        SpaceId = spaceId;
        Title = title;
        Description = description;
        Status = status;
        Priority = priority;
        AssigneeId = assigneeId;
        CreatedBy = createdBy;
        DueDate = dueDate;
        SortOrder = sortOrder;
        var utcNow = DateTimeOffset.UtcNow;
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public static TaskItem Create(
        Guid id,
        Guid spaceId,
        Guid createdBy,
        string title,
        string? description = null,
        TaskStatus status = TaskStatus.Todo,
        TaskPriority priority = TaskPriority.None,
        Guid? assigneeId = null,
        DateOnly? dueDate = null,
        int sortOrder = 0)
    {
        var normalizedTitle = Guard.AgainstNullOrWhiteSpace(title, nameof(title)).Trim();

        if (normalizedTitle.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Task title must not exceed {MaxTitleLength} characters.", nameof(title));
        }

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Task description must not exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        return new TaskItem(
            id,
            spaceId,
            normalizedTitle,
            description,
            status,
            priority,
            assigneeId,
            createdBy,
            dueDate,
            sortOrder);
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public void Update(
        string title,
        string? description,
        TaskStatus status,
        TaskPriority priority,
        Guid? assigneeId,
        DateOnly? dueDate,
        int sortOrder,
        DateTimeOffset utcNow)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted tasks cannot be updated.");
        }

        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)).Trim();

        if (Title.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Task title must not exceed {MaxTitleLength} characters.", nameof(title));
        }

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Task description must not exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        Description = description;
        Status = status;
        Priority = priority;
        AssigneeId = assigneeId;
        DueDate = dueDate;
        SortOrder = sortOrder;
        UpdatedAt = utcNow;
    }

    public void Move(TaskStatus status, int sortOrder, DateTimeOffset utcNow)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted tasks cannot be moved.");
        }

        Status = status;
        SortOrder = sortOrder;
        UpdatedAt = utcNow;
    }

    public void MarkDeleted(DateTimeOffset utcNow)
    {
        DeletedAt = utcNow;
        UpdatedAt = utcNow;
    }
}
