namespace WhyHub.Application.Explorer.Dtos;

public sealed record BlockchainBlockSummaryDto(
    ulong Index,
    string Hash,
    string PreviousHash,
    string Timestamp,
    int TransactionCount);

public sealed record BlockchainBlockDetailDto(
    ulong Index,
    string Hash,
    string PreviousHash,
    string Timestamp,
    IReadOnlyList<BlockchainTransactionDto> Transactions);

public sealed record BlockchainTransactionDto(
    string Id,
    string ContentHash,
    string Signature,
    string BlockHash,
    DateTimeOffset AnchoredAt,
    string MetadataJson);

public sealed record BlockchainVerifyResultDto(
    bool Valid,
    string? TxId,
    string? BlockHash,
    string? Signature);
