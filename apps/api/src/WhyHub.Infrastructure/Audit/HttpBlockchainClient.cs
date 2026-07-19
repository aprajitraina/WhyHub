namespace WhyHub.Infrastructure.Audit;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Explorer.Dtos;

public sealed class HttpBlockchainClient : IBlockchainClient
{
    private readonly HttpClient _httpClient;

    public HttpBlockchainClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<BlockchainAnchorResult> SubmitAuditTransactionAsync(
        string contentHash,
        string metadataJson,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "/api/v1/chain/transactions",
            new SubmitTransactionRequest(contentHash, ParseMetadata(metadataJson)),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AnchorResponse>(cancellationToken);

        if (result is null)
        {
            throw new InvalidOperationException("Blockchain service returned an empty anchor response.");
        }

        return new BlockchainAnchorResult(
            result.TxId,
            result.BlockHash,
            result.ContentHash,
            result.Signature,
            result.AnchoredAt);
    }

    public async Task<BlockchainVerifyResult> VerifyContentHashAsync(
        string contentHash,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "/api/v1/explorer/verify",
            new VerifyRequest(contentHash),
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<VerifyResponse>(cancellationToken);

        if (result is null)
        {
            throw new InvalidOperationException("Blockchain service returned an empty verify response.");
        }

        return new BlockchainVerifyResult(
            result.Valid,
            result.TxId,
            result.BlockHash,
            result.Signature);
    }

    public async Task<PagedResult<BlockchainBlockSummaryDto>> ListBlocksAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            $"/api/v1/explorer/blocks?page={page}&page_size={pageSize}",
            cancellationToken);

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedBlocksResponse>(cancellationToken);

        if (result is null)
        {
            throw new InvalidOperationException("Blockchain service returned an empty block list.");
        }

        var items = result.Items
            .Select(item => new BlockchainBlockSummaryDto(
                item.Index,
                item.Hash,
                item.PreviousHash,
                item.Timestamp,
                (int)item.TransactionCount))
            .ToList();

        return new PagedResult<BlockchainBlockSummaryDto>(
            items,
            (int)result.Page,
            (int)result.PageSize,
            (int)result.TotalCount);
    }

    public async Task<BlockchainBlockDetailDto> GetBlockByHashAsync(
        string blockHash,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            $"/api/v1/explorer/blocks/{Uri.EscapeDataString(blockHash)}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new NotFoundAppException("Block was not found.");
        }

        response.EnsureSuccessStatusCode();
        var block = await response.Content.ReadFromJsonAsync<BlockResponse>(cancellationToken);

        if (block is null)
        {
            throw new InvalidOperationException("Blockchain service returned an empty block.");
        }

        return new BlockchainBlockDetailDto(
            block.Index,
            block.Hash,
            block.PreviousHash,
            block.Timestamp,
            block.Transactions.Select(ToTransactionDto).ToList());
    }

    public async Task<BlockchainTransactionDto> GetTransactionAsync(
        string transactionId,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            $"/api/v1/explorer/transactions/{Uri.EscapeDataString(transactionId)}",
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new NotFoundAppException("Transaction was not found.");
        }

        response.EnsureSuccessStatusCode();
        var transaction = await response.Content.ReadFromJsonAsync<TransactionResponse>(cancellationToken);

        if (transaction is null)
        {
            throw new InvalidOperationException("Blockchain service returned an empty transaction.");
        }

        return ToTransactionDto(transaction);
    }

    private static object ParseMetadata(string metadataJson)
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<object>(metadataJson) ?? new { };
        }
        catch (Exception)
        {
            return new { raw = metadataJson };
        }
    }

    private static BlockchainTransactionDto ToTransactionDto(TransactionResponse transaction) =>
        new(
            transaction.Id,
            transaction.ContentHash,
            transaction.Signature,
            transaction.BlockHash,
            transaction.AnchoredAt,
            transaction.Metadata.GetRawText());

    private sealed record SubmitTransactionRequest(
        [property: JsonPropertyName("content_hash")] string ContentHash,
        [property: JsonPropertyName("metadata")] object Metadata);

    private sealed record VerifyRequest(
        [property: JsonPropertyName("content_hash")] string ContentHash);

    private sealed record AnchorResponse(
        [property: JsonPropertyName("tx_id")] string TxId,
        [property: JsonPropertyName("block_hash")] string BlockHash,
        [property: JsonPropertyName("content_hash")] string ContentHash,
        [property: JsonPropertyName("signature")] string Signature,
        [property: JsonPropertyName("anchored_at")] DateTimeOffset AnchoredAt);

    private sealed record VerifyResponse(
        [property: JsonPropertyName("valid")] bool Valid,
        [property: JsonPropertyName("tx_id")] string? TxId,
        [property: JsonPropertyName("block_hash")] string? BlockHash,
        [property: JsonPropertyName("signature")] string? Signature);

    private sealed record PagedBlocksResponse(
        [property: JsonPropertyName("items")] IReadOnlyList<BlockSummaryResponse> Items,
        [property: JsonPropertyName("page")] ulong Page,
        [property: JsonPropertyName("page_size")] ulong PageSize,
        [property: JsonPropertyName("total_count")] ulong TotalCount);

    private sealed record BlockSummaryResponse(
        [property: JsonPropertyName("index")] ulong Index,
        [property: JsonPropertyName("hash")] string Hash,
        [property: JsonPropertyName("previous_hash")] string PreviousHash,
        [property: JsonPropertyName("timestamp")] string Timestamp,
        [property: JsonPropertyName("transaction_count")] ulong TransactionCount);

    private sealed record BlockResponse(
        [property: JsonPropertyName("index")] ulong Index,
        [property: JsonPropertyName("hash")] string Hash,
        [property: JsonPropertyName("previous_hash")] string PreviousHash,
        [property: JsonPropertyName("timestamp")] string Timestamp,
        [property: JsonPropertyName("transactions")] IReadOnlyList<TransactionResponse> Transactions);

    private sealed record TransactionResponse(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("content_hash")] string ContentHash,
        [property: JsonPropertyName("signature")] string Signature,
        [property: JsonPropertyName("block_hash")] string BlockHash,
        [property: JsonPropertyName("anchored_at")] DateTimeOffset AnchoredAt,
        [property: JsonPropertyName("metadata")] System.Text.Json.JsonElement Metadata);
}
