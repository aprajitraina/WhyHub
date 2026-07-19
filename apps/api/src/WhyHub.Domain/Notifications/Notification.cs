namespace WhyHub.Domain.Notifications;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class Notification : Entity
{
    public const int MaxTypeLength = 64;
    public const int MaxTitleLength = 200;
    public const int MaxMessageLength = 1000;
    public const int MaxActionUrlLength = 512;
    public const int MaxResourceTypeLength = 64;

    public Guid UserId { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public string? ActionUrl { get; private set; }

    public Guid? SpaceId { get; private set; }

    public string? ResourceType { get; private set; }

    public Guid? ResourceId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ReadAt { get; private set; }

    private Notification()
    {
    }

    private Notification(
        Guid id,
        Guid userId,
        string type,
        string title,
        string message,
        string? actionUrl,
        Guid? spaceId,
        string? resourceType,
        Guid? resourceId,
        DateTimeOffset createdAt)
        : base(id)
    {
        UserId = userId;
        Type = type;
        Title = title;
        Message = message;
        ActionUrl = actionUrl;
        SpaceId = spaceId;
        ResourceType = resourceType;
        ResourceId = resourceId;
        CreatedAt = createdAt;
    }

    public static Notification Create(
        Guid id,
        Guid userId,
        string type,
        string title,
        string message,
        string? actionUrl,
        Guid? spaceId,
        string? resourceType,
        Guid? resourceId,
        DateTimeOffset createdAt)
    {
        var normalizedType = Guard.AgainstNullOrWhiteSpace(type, nameof(type)).Trim();
        var normalizedTitle = Guard.AgainstNullOrWhiteSpace(title, nameof(title)).Trim();
        var normalizedMessage = Guard.AgainstNullOrWhiteSpace(message, nameof(message)).Trim();

        ValidateLength(normalizedType, MaxTypeLength, nameof(type));
        ValidateLength(normalizedTitle, MaxTitleLength, nameof(title));
        ValidateLength(normalizedMessage, MaxMessageLength, nameof(message));

        if (actionUrl is not null)
        {
            var normalizedUrl = actionUrl.Trim();
            if (normalizedUrl.Length > MaxActionUrlLength)
            {
                throw new ArgumentException($"Action URL must not exceed {MaxActionUrlLength} characters.", nameof(actionUrl));
            }

            actionUrl = normalizedUrl;
        }

        if (resourceType is not null)
        {
            var normalizedResourceType = resourceType.Trim();
            if (normalizedResourceType.Length > MaxResourceTypeLength)
            {
                throw new ArgumentException(
                    $"Resource type must not exceed {MaxResourceTypeLength} characters.",
                    nameof(resourceType));
            }

            resourceType = normalizedResourceType;
        }

        return new Notification(
            id,
            userId,
            normalizedType,
            normalizedTitle,
            normalizedMessage,
            actionUrl,
            spaceId,
            resourceType,
            resourceId,
            createdAt);
    }

    public void MarkRead(DateTimeOffset readAt) => ReadAt = readAt;

    private static void ValidateLength(string value, int maxLength, string parameterName)
    {
        if (value.Length > maxLength)
        {
            throw new ArgumentException($"{parameterName} must not exceed {maxLength} characters.", parameterName);
        }
    }
}
