namespace WhyHub.Domain.Chat;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class Message : Entity
{
    public const int MaxContentLength = 8000;

    public Guid SpaceId { get; private set; }

    public Guid SenderId { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public Guid? AttachmentFileId { get; private set; }

    public DateTimeOffset? EditedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Message()
    {
    }

    private Message(Guid id, Guid spaceId, Guid senderId, string content, Guid? attachmentFileId)
        : base(id)
    {
        SpaceId = spaceId;
        SenderId = senderId;
        Content = content;
        AttachmentFileId = attachmentFileId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Message Create(Guid id, Guid spaceId, Guid senderId, string content, Guid? attachmentFileId = null)
    {
        var normalizedContent = Guard.AgainstNullOrWhiteSpace(content, nameof(content)).Trim();

        if (normalizedContent.Length > MaxContentLength)
        {
            throw new ArgumentException($"Message content must not exceed {MaxContentLength} characters.", nameof(content));
        }

        return new Message(id, spaceId, senderId, normalizedContent, attachmentFileId);
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public void Edit(string content, DateTimeOffset utcNow)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted messages cannot be edited.");
        }

        Content = Guard.AgainstNullOrWhiteSpace(content, nameof(content)).Trim();

        if (Content.Length > MaxContentLength)
        {
            throw new ArgumentException($"Message content must not exceed {MaxContentLength} characters.", nameof(content));
        }

        EditedAt = utcNow;
    }

    public void MarkDeleted(DateTimeOffset utcNow)
    {
        if (IsDeleted)
        {
            return;
        }

        DeletedAt = utcNow;
        Content = string.Empty;
    }
}
