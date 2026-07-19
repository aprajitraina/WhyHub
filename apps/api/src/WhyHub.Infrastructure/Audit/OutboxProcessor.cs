namespace WhyHub.Infrastructure.Audit;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Audit;

public sealed partial class OutboxProcessor : IOutboxProcessor
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IBlockchainClient _blockchainClient;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(
        IApplicationDbContext dbContext,
        IBlockchainClient blockchainClient,
        IDateTimeProvider dateTimeProvider,
        ILogger<OutboxProcessor> logger)
    {
        _dbContext = dbContext;
        _blockchainClient = blockchainClient;
        _dateTimeProvider = dateTimeProvider;
        _logger = logger;
    }

    public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = _dateTimeProvider.UtcNow;
        var pendingMessages = await _dbContext.OutboxMessages
            .Where(message => message.ProcessedAt == null && message.RetryCount < OutboxMessage.MaxRetries)
            .OrderBy(message => message.CreatedAt)
            .Take(20)
            .ToListAsync(cancellationToken);

        var processedCount = 0;

        foreach (var message in pendingMessages)
        {
            if (!string.Equals(message.Type, OutboxMessageTypes.AuditAnchor, StringComparison.Ordinal))
            {
                message.MarkProcessed(utcNow);
                processedCount++;
                continue;
            }

            try
            {
                var payload = JsonSerializer.Deserialize<AuditAnchorOutboxPayload>(message.PayloadJson);
                if (payload is null)
                {
                    throw new InvalidOperationException("Outbox payload could not be deserialized.");
                }

                var anchor = await _blockchainClient.SubmitAuditTransactionAsync(
                    payload.ContentHash,
                    payload.MetadataJson,
                    cancellationToken);

                var auditEvent = await _dbContext.AuditEvents
                    .FirstOrDefaultAsync(item => item.Id == payload.AuditEventId, cancellationToken);

                if (auditEvent is not null)
                {
                    auditEvent.MarkAnchored(anchor.TxId, anchor.BlockHash);
                }

                var existingChainTransaction = await _dbContext.ChainTransactions
                    .AnyAsync(item => item.ChainTxId == anchor.TxId, cancellationToken);

                if (!existingChainTransaction)
                {
                    _dbContext.ChainTransactions.Add(ChainTransaction.Create(
                        Guid.NewGuid(),
                        anchor.TxId,
                        anchor.BlockHash,
                        anchor.ContentHash,
                        anchor.Signature,
                        anchor.AnchoredAt));
                }

                message.MarkProcessed(utcNow);
                processedCount++;
            }
            catch (Exception exception)
            {
                message.IncrementRetry();
                LogOutboxProcessingFailed(_logger, exception, message.Id, message.RetryCount);
            }
        }

        if (processedCount > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return processedCount;
    }

    [LoggerMessage(
        EventId = 4100,
        Level = LogLevel.Warning,
        Message = "Failed to process outbox message {OutboxMessageId} (retry {RetryCount})")]
    private static partial void LogOutboxProcessingFailed(
        ILogger logger,
        Exception exception,
        Guid outboxMessageId,
        int retryCount);
}
