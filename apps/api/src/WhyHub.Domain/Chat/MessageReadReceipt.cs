namespace WhyHub.Domain.Chat;

using WhyHub.SharedKernel.Entities;

public sealed class MessageReadReceipt : Entity
{
    public Guid MessageId { get; private set; }

    public Guid UserId { get; private set; }

    public DateTimeOffset ReadAt { get; private set; }

    private MessageReadReceipt()
    {
    }

    private MessageReadReceipt(Guid id, Guid messageId, Guid userId, DateTimeOffset readAt)
        : base(id)
    {
        MessageId = messageId;
        UserId = userId;
        ReadAt = readAt;
    }

    public static MessageReadReceipt Create(Guid id, Guid messageId, Guid userId, DateTimeOffset readAt) =>
        new(id, messageId, userId, readAt);
}
