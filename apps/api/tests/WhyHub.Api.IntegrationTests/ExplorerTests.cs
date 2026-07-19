namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using WhyHub.Application.Common.Interfaces;

public sealed class ExplorerTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public ExplorerTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Explorer_ShouldListBlocksTransactionsAndVerifyAnchoredAudit()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Explorer Space",
            description = "Explorer integration workspace",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        using var uploadContent = new MultipartFormDataContent();
        uploadContent.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("explorer payload")), "file", "explorer.txt");

        var uploadResponse = await _client.PostAsync($"/api/v1/spaces/{space!.Id}/files", uploadContent);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        await ProcessOutboxAsync();

        var blocksResponse = await _client.GetAsync("/api/v1/explorer/blocks?page=1&pageSize=10");
        blocksResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var blocks = await blocksResponse.Content.ReadFromJsonAsync<PagedBlocksResponse>();
        blocks!.Items.Should().NotBeEmpty();
        var anchoredBlock = blocks.Items.First(block => block.TransactionCount > 0);

        var blockResponse = await _client.GetAsync($"/api/v1/explorer/blocks/{Uri.EscapeDataString(anchoredBlock.Hash)}");
        blockResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var block = await blockResponse.Content.ReadFromJsonAsync<BlockDetailResponse>();
        block!.Transactions.Should().ContainSingle();

        var transactionId = block.Transactions[0].Id;
        var transactionResponse = await _client.GetAsync($"/api/v1/explorer/transactions/{transactionId}");
        transactionResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var auditResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/audit-events");
        var auditPage = await auditResponse.Content.ReadFromJsonAsync<PagedAuditEventsResponse>();
        var auditEvent = auditPage!.Items.Single(item => item.Action == "file.uploaded");

        var verifyResponse = await _client.PostAsJsonAsync(
            "/api/v1/explorer/verify",
            new { contentHash = auditEvent.ContentHash });
        verifyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var verify = await verifyResponse.Content.ReadFromJsonAsync<VerifyResponse>();
        verify!.Valid.Should().BeTrue();

        var auditVerifyResponse = await _client.PostAsync(
            $"/api/v1/spaces/{space.Id}/audit-events/{auditEvent.Id}/verify",
            null);
        auditVerifyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var auditVerify = await auditVerifyResponse.Content.ReadFromJsonAsync<VerifyResponse>();
        auditVerify!.Valid.Should().BeTrue();
        auditVerify.TxId.Should().Be(auditEvent.ChainTxId);
    }

    private async Task ProcessOutboxAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IOutboxProcessor>();
        var processed = await processor.ProcessPendingAsync();
        processed.Should().BeGreaterThan(0);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name);

    private sealed record PagedBlocksResponse(
        IReadOnlyList<BlockSummaryResponse> Items,
        int Page,
        int PageSize,
        int TotalCount);

    private sealed record BlockSummaryResponse(
        ulong Index,
        string Hash,
        string PreviousHash,
        string Timestamp,
        int TransactionCount);

    private sealed record BlockDetailResponse(
        ulong Index,
        string Hash,
        string PreviousHash,
        string Timestamp,
        IReadOnlyList<TransactionResponse> Transactions);

    private sealed record TransactionResponse(
        string Id,
        string ContentHash,
        string Signature,
        string BlockHash,
        DateTimeOffset AnchoredAt,
        string MetadataJson);

    private sealed record PagedAuditEventsResponse(IReadOnlyList<AuditEventResponse> Items, int TotalCount, int Page, int PageSize);

    private sealed record AuditEventResponse(
        Guid Id,
        string Action,
        string ContentHash,
        string? ChainTxId,
        string? ChainBlockHash);

    private sealed record VerifyResponse(bool Valid, string? TxId, string? BlockHash, string? Signature);
}
