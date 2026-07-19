namespace WhyHub.Domain.Audit;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class AuditEvent : Entity
{
    public const int MaxActionLength = 100;
    public const int MaxResourceTypeLength = 64;
    public const int MaxContentHashLength = 128;
    public const int MaxChainReferenceLength = 128;

    public Guid SpaceId { get; private set; }

    public Guid ActorId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string ResourceType { get; private set; } = string.Empty;

    public Guid ResourceId { get; private set; }

    public string ContentHash { get; private set; } = string.Empty;

    public string? ChainTxId { get; private set; }

    public string? ChainBlockHash { get; private set; }

    public string MetadataJson { get; private set; } = "{}";

    public DateTimeOffset OccurredAt { get; private set; }

    private AuditEvent()
    {
    }

    private AuditEvent(
        Guid id,
        Guid spaceId,
        Guid actorId,
        string action,
        string resourceType,
        Guid resourceId,
        string contentHash,
        string metadataJson,
        DateTimeOffset occurredAt)
        : base(id)
    {
        SpaceId = spaceId;
        ActorId = actorId;
        Action = action;
        ResourceType = resourceType;
        ResourceId = resourceId;
        ContentHash = contentHash;
        MetadataJson = metadataJson;
        OccurredAt = occurredAt;
    }

    public static AuditEvent Create(
        Guid id,
        Guid spaceId,
        Guid actorId,
        string action,
        string resourceType,
        Guid resourceId,
        string contentHash,
        string metadataJson,
        DateTimeOffset occurredAt)
    {
        var normalizedAction = Guard.AgainstNullOrWhiteSpace(action, nameof(action)).Trim();
        var normalizedResourceType = Guard.AgainstNullOrWhiteSpace(resourceType, nameof(resourceType)).Trim();
        var normalizedContentHash = Guard.AgainstNullOrWhiteSpace(contentHash, nameof(contentHash)).Trim();
        var normalizedMetadata = Guard.AgainstNullOrWhiteSpace(metadataJson, nameof(metadataJson)).Trim();

        if (normalizedAction.Length > MaxActionLength)
        {
            throw new ArgumentException($"Action must not exceed {MaxActionLength} characters.", nameof(action));
        }

        if (normalizedResourceType.Length > MaxResourceTypeLength)
        {
            throw new ArgumentException(
                $"Resource type must not exceed {MaxResourceTypeLength} characters.",
                nameof(resourceType));
        }

        if (normalizedContentHash.Length > MaxContentHashLength)
        {
            throw new ArgumentException(
                $"Content hash must not exceed {MaxContentHashLength} characters.",
                nameof(contentHash));
        }

        return new AuditEvent(
            id,
            spaceId,
            actorId,
            normalizedAction,
            normalizedResourceType,
            resourceId,
            normalizedContentHash,
            normalizedMetadata,
            occurredAt);
    }

    public void MarkAnchored(string chainTxId, string chainBlockHash)
    {
        ChainTxId = Guard.AgainstNullOrWhiteSpace(chainTxId, nameof(chainTxId)).Trim();
        ChainBlockHash = Guard.AgainstNullOrWhiteSpace(chainBlockHash, nameof(chainBlockHash)).Trim();

        if (ChainTxId.Length > MaxChainReferenceLength)
        {
            throw new ArgumentException(
                $"Chain transaction id must not exceed {MaxChainReferenceLength} characters.",
                nameof(chainTxId));
        }

        if (ChainBlockHash.Length > MaxChainReferenceLength)
        {
            throw new ArgumentException(
                $"Chain block hash must not exceed {MaxChainReferenceLength} characters.",
                nameof(chainBlockHash));
        }
    }
}
