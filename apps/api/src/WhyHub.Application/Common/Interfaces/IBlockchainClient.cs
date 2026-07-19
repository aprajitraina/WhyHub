namespace WhyHub.Application.Common.Interfaces;

using WhyHub.Application.Common.Models;
using WhyHub.Application.Explorer.Dtos;

public interface IBlockchainClient
{
    Task<BlockchainAnchorResult> SubmitAuditTransactionAsync(
        string contentHash,
        string metadataJson,
        CancellationToken cancellationToken = default);

    Task<BlockchainVerifyResult> VerifyContentHashAsync(
        string contentHash,
        CancellationToken cancellationToken = default);

    Task<PagedResult<BlockchainBlockSummaryDto>> ListBlocksAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<BlockchainBlockDetailDto> GetBlockByHashAsync(
        string blockHash,
        CancellationToken cancellationToken = default);

    Task<BlockchainTransactionDto> GetTransactionAsync(
        string transactionId,
        CancellationToken cancellationToken = default);
}

public sealed record BlockchainAnchorResult(
    string TxId,
    string BlockHash,
    string ContentHash,
    string Signature,
    DateTimeOffset AnchoredAt);

public sealed record BlockchainVerifyResult(
    bool Valid,
    string? TxId,
    string? BlockHash,
    string? Signature);
