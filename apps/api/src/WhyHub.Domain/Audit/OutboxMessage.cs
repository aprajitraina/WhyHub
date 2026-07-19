namespace WhyHub.Domain.Audit;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class OutboxMessage : Entity
{
    public const int MaxTypeLength = 64;
    public const int MaxRetries = 10;

    public string Type { get; private set; } = string.Empty;

    public string PayloadJson { get; private set; } = "{}";

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public int RetryCount { get; private set; }

    private OutboxMessage()
    {
    }

    private OutboxMessage(Guid id, string type, string payloadJson, DateTimeOffset createdAt)
        : base(id)
    {
        Type = type;
        PayloadJson = payloadJson;
        CreatedAt = createdAt;
    }

    public static OutboxMessage Create(Guid id, string type, string payloadJson, DateTimeOffset createdAt)
    {
        var normalizedType = Guard.AgainstNullOrWhiteSpace(type, nameof(type)).Trim();
        var normalizedPayload = Guard.AgainstNullOrWhiteSpace(payloadJson, nameof(payloadJson)).Trim();

        if (normalizedType.Length > MaxTypeLength)
        {
            throw new ArgumentException($"Type must not exceed {MaxTypeLength} characters.", nameof(type));
        }

        return new OutboxMessage(id, normalizedType, normalizedPayload, createdAt);
    }

    public void MarkProcessed(DateTimeOffset processedAt) => ProcessedAt = processedAt;

    public void IncrementRetry() => RetryCount++;
}
