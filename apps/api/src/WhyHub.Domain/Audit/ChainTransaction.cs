namespace WhyHub.Domain.Audit;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class ChainTransaction : Entity
{
    public const int MaxReferenceLength = 128;
    public const int MaxSignatureLength = 256;

    public string ChainTxId { get; private set; } = string.Empty;

    public string BlockHash { get; private set; } = string.Empty;

    public string ContentHash { get; private set; } = string.Empty;

    public string Signature { get; private set; } = string.Empty;

    public DateTimeOffset AnchoredAt { get; private set; }

    private ChainTransaction()
    {
    }

    private ChainTransaction(
        Guid id,
        string chainTxId,
        string blockHash,
        string contentHash,
        string signature,
        DateTimeOffset anchoredAt)
        : base(id)
    {
        ChainTxId = chainTxId;
        BlockHash = blockHash;
        ContentHash = contentHash;
        Signature = signature;
        AnchoredAt = anchoredAt;
    }

    public static ChainTransaction Create(
        Guid id,
        string chainTxId,
        string blockHash,
        string contentHash,
        string signature,
        DateTimeOffset anchoredAt)
    {
        var normalizedChainTxId = Guard.AgainstNullOrWhiteSpace(chainTxId, nameof(chainTxId)).Trim();
        var normalizedBlockHash = Guard.AgainstNullOrWhiteSpace(blockHash, nameof(blockHash)).Trim();
        var normalizedContentHash = Guard.AgainstNullOrWhiteSpace(contentHash, nameof(contentHash)).Trim();
        var normalizedSignature = Guard.AgainstNullOrWhiteSpace(signature, nameof(signature)).Trim();

        ValidateLength(normalizedChainTxId, nameof(chainTxId));
        ValidateLength(normalizedBlockHash, nameof(blockHash));
        ValidateLength(normalizedContentHash, nameof(contentHash));

        if (normalizedSignature.Length > MaxSignatureLength)
        {
            throw new ArgumentException(
                $"Signature must not exceed {MaxSignatureLength} characters.",
                nameof(signature));
        }

        return new ChainTransaction(
            id,
            normalizedChainTxId,
            normalizedBlockHash,
            normalizedContentHash,
            normalizedSignature,
            anchoredAt);
    }

    private static void ValidateLength(string value, string parameterName)
    {
        if (value.Length > MaxReferenceLength)
        {
            throw new ArgumentException(
                $"{parameterName} must not exceed {MaxReferenceLength} characters.",
                parameterName);
        }
    }
}
