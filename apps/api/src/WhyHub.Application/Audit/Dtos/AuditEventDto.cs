namespace WhyHub.Application.Audit.Dtos;

public sealed record AuditEventDto(
    Guid Id,
    Guid SpaceId,
    Guid ActorId,
    string Action,
    string ResourceType,
    Guid ResourceId,
    string ContentHash,
    string? ChainTxId,
    string? ChainBlockHash,
    string MetadataJson,
    DateTimeOffset OccurredAt);
