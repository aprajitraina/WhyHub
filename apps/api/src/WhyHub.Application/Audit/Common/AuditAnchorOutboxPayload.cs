namespace WhyHub.Application.Audit.Common;

using System.Text.Json.Serialization;

public sealed record AuditAnchorOutboxPayload(
    [property: JsonPropertyName("auditEventId")] Guid AuditEventId,
    [property: JsonPropertyName("contentHash")] string ContentHash,
    [property: JsonPropertyName("spaceId")] Guid SpaceId,
    [property: JsonPropertyName("action")] string Action,
    [property: JsonPropertyName("metadataJson")] string MetadataJson);
