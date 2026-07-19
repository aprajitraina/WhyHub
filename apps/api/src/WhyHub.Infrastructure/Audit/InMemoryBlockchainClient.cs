namespace WhyHub.Infrastructure.Audit;

using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Explorer.Dtos;

public sealed class InMemoryBlockchainClient : IBlockchainClient
{
    private readonly ConcurrentDictionary<string, BlockchainAnchorResult> _byContentHash = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, StoredTransaction> _byTxId = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, StoredBlock> _byBlockHash = new(StringComparer.Ordinal);
    private readonly object _chainLock = new();
    private readonly List<StoredBlock> _blocks = [];
    private readonly byte[] _signingKey;

    public InMemoryBlockchainClient()
    {
        _signingKey = SHA256.HashData(Encoding.UTF8.GetBytes("WhyHub.Test.Blockchain.SigningKey"));

        var genesis = new StoredBlock(
            0,
            "0",
            ComputeGenesisHash(),
            "1970-01-01T00:00:00Z",
            []);

        _blocks.Add(genesis);
        _byBlockHash[genesis.Hash] = genesis;
    }

    public Task<BlockchainAnchorResult> SubmitAuditTransactionAsync(
        string contentHash,
        string metadataJson,
        CancellationToken cancellationToken = default)
    {
        if (_byContentHash.TryGetValue(contentHash, out var existing))
        {
            return Task.FromResult(existing);
        }

        lock (_chainLock)
        {
            if (_byContentHash.TryGetValue(contentHash, out existing))
            {
                return Task.FromResult(existing);
            }

            var anchoredAt = DateTimeOffset.UtcNow;
            var signature = Sign(contentHash);
            var previousBlock = _blocks[^1];
            var timestamp = anchoredAt.ToString("O");
            var blockHash = ComputeBlockHash((ulong)_blocks.Count, previousBlock.Hash, timestamp, [contentHash]);
            var txId = Guid.NewGuid().ToString();

            var transaction = new StoredTransaction(
                txId,
                contentHash,
                signature,
                blockHash,
                anchoredAt,
                metadataJson);

            var block = new StoredBlock(
                (ulong)_blocks.Count,
                previousBlock.Hash,
                blockHash,
                timestamp,
                [transaction]);

            _blocks.Add(block);
            _byBlockHash[blockHash] = block;
            _byTxId[txId] = transaction;

            var anchor = new BlockchainAnchorResult(txId, blockHash, contentHash, signature, anchoredAt);
            _byContentHash[contentHash] = anchor;
            return Task.FromResult(anchor);
        }
    }

    public Task<BlockchainVerifyResult> VerifyContentHashAsync(
        string contentHash,
        CancellationToken cancellationToken = default)
    {
        if (!_byContentHash.TryGetValue(contentHash, out var anchored))
        {
            return Task.FromResult(new BlockchainVerifyResult(false, null, null, null));
        }

        var valid = string.Equals(Sign(contentHash), anchored.Signature, StringComparison.Ordinal);
        return Task.FromResult(new BlockchainVerifyResult(
            valid,
            anchored.TxId,
            anchored.BlockHash,
            anchored.Signature));
    }

    public Task<PagedResult<BlockchainBlockSummaryDto>> ListBlocksAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var skip = (page - 1) * pageSize;

        var items = _blocks
            .AsEnumerable()
            .Reverse()
            .Skip(skip)
            .Take(pageSize)
            .Select(block => new BlockchainBlockSummaryDto(
                block.Index,
                block.Hash,
                block.PreviousHash,
                block.Timestamp,
                block.Transactions.Count))
            .ToList();

        return Task.FromResult(new PagedResult<BlockchainBlockSummaryDto>(
            items,
            page,
            pageSize,
            _blocks.Count));
    }

    public Task<BlockchainBlockDetailDto> GetBlockByHashAsync(
        string blockHash,
        CancellationToken cancellationToken = default)
    {
        if (!_byBlockHash.TryGetValue(blockHash, out var block))
        {
            throw new NotFoundAppException("Block was not found.");
        }

        return Task.FromResult(ToBlockDetail(block));
    }

    public Task<BlockchainTransactionDto> GetTransactionAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        if (!_byTxId.TryGetValue(transactionId, out var transaction))
        {
            throw new NotFoundAppException("Transaction was not found.");
        }

        return Task.FromResult(ToTransactionDto(transaction));
    }

    private string Sign(string contentHash)
    {
        using var hmac = new HMACSHA256(_signingKey);
        var digest = hmac.ComputeHash(Encoding.UTF8.GetBytes(contentHash));
        return Convert.ToHexString(digest).ToLowerInvariant();
    }

    private static string ComputeGenesisHash()
    {
        return ComputeBlockHash(0, "0", "1970-01-01T00:00:00Z", []);
    }

    private static string ComputeBlockHash(ulong index, string previousHash, string timestamp, IReadOnlyList<string> txHashes)
    {
        var payload = $"{index}|{previousHash}|{timestamp}|{string.Join(',', txHashes)}";
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return $"sha256:{Convert.ToHexString(digest).ToLowerInvariant()}";
    }

    private static BlockchainBlockDetailDto ToBlockDetail(StoredBlock block) =>
        new(
            block.Index,
            block.Hash,
            block.PreviousHash,
            block.Timestamp,
            block.Transactions.Select(ToTransactionDto).ToList());

    private static BlockchainTransactionDto ToTransactionDto(StoredTransaction transaction) =>
        new(
            transaction.Id,
            transaction.ContentHash,
            transaction.Signature,
            transaction.BlockHash,
            transaction.AnchoredAt,
            transaction.MetadataJson);

    private sealed record StoredBlock(
        ulong Index,
        string PreviousHash,
        string Hash,
        string Timestamp,
        IReadOnlyList<StoredTransaction> Transactions);

    private sealed record StoredTransaction(
        string Id,
        string ContentHash,
        string Signature,
        string BlockHash,
        DateTimeOffset AnchoredAt,
        string MetadataJson);
}
