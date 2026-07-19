namespace WhyHub.Infrastructure.Audit;

using System.Text.Json;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Audit;

public sealed class AuditRecorder : IAuditRecorder
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuditRecorder(IApplicationDbContext dbContext, IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public void Record(
        Guid spaceId,
        Guid actorId,
        string action,
        string resourceType,
        Guid resourceId,
        object metadata)
    {
        var occurredAt = _dateTimeProvider.UtcNow;
        var metadataJson = JsonSerializer.Serialize(metadata);
        var contentHash = AuditContentHasher.ComputeHash(new AuditCanonicalPayload(
            spaceId,
            actorId,
            action,
            resourceType,
            resourceId,
            occurredAt));

        var auditEventId = Guid.NewGuid();
        var auditEvent = AuditEvent.Create(
            auditEventId,
            spaceId,
            actorId,
            action,
            resourceType,
            resourceId,
            contentHash,
            metadataJson,
            occurredAt);

        var outboxPayload = new AuditAnchorOutboxPayload(
            auditEventId,
            contentHash,
            spaceId,
            action,
            metadataJson);

        var outboxMessage = OutboxMessage.Create(
            Guid.NewGuid(),
            OutboxMessageTypes.AuditAnchor,
            JsonSerializer.Serialize(outboxPayload),
            occurredAt);

        _dbContext.AuditEvents.Add(auditEvent);
        _dbContext.OutboxMessages.Add(outboxMessage);
    }
}
