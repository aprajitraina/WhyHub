namespace WhyHub.Domain.Users;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class UserActivityEvent : Entity
{
    public const int MaxEventTypeLength = 100;
    public const int MaxDescriptionLength = 500;

    public Guid UserId { get; private set; }

    public string EventType { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAt { get; private set; }

    private UserActivityEvent()
    {
    }

    private UserActivityEvent(Guid id, Guid userId, string eventType, string description, DateTimeOffset occurredAt)
        : base(id)
    {
        UserId = userId;
        EventType = eventType;
        Description = description;
        OccurredAt = occurredAt;
    }

    public static UserActivityEvent Create(Guid id, Guid userId, string eventType, string description, DateTimeOffset occurredAt)
    {
        var type = Guard.AgainstNullOrWhiteSpace(eventType, nameof(eventType)).Trim();
        var summary = Guard.AgainstNullOrWhiteSpace(description, nameof(description)).Trim();

        if (type.Length > MaxEventTypeLength)
        {
            throw new ArgumentException($"Event type must not exceed {MaxEventTypeLength} characters.", nameof(eventType));
        }

        if (summary.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Description must not exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        return new UserActivityEvent(id, userId, type, summary, occurredAt);
    }
}
