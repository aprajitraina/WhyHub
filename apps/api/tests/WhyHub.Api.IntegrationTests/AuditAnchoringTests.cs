namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using WhyHub.Application.Common.Interfaces;

public sealed class AuditAnchoringTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public AuditAnchoringTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FileUpload_ShouldCreateAnchoredAuditEvent()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Audit Space",
            description = "Audit anchoring workspace",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        using var uploadContent = new MultipartFormDataContent();
        uploadContent.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("audit payload")), "file", "audit.txt");

        var uploadResponse = await _client.PostAsync($"/api/v1/spaces/{space!.Id}/files", uploadContent);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        await ProcessOutboxAsync();

        var auditResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/audit-events");
        auditResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var auditPage = await auditResponse.Content.ReadFromJsonAsync<PagedAuditEventsResponse>();
        auditPage!.Items.Should().ContainSingle(item => item.Action == "file.uploaded");
        var auditEvent = auditPage.Items.Single(item => item.Action == "file.uploaded");
        auditEvent.ChainTxId.Should().NotBeNullOrWhiteSpace();
        auditEvent.ChainBlockHash.Should().NotBeNullOrWhiteSpace();

        using var scope = _factory.Services.CreateScope();
        var blockchainClient = scope.ServiceProvider.GetRequiredService<IBlockchainClient>();
        var verification = await blockchainClient.VerifyContentHashAsync(auditEvent.ContentHash);
        verification.Valid.Should().BeTrue();
        verification.TxId.Should().Be(auditEvent.ChainTxId);
    }

    private async Task ProcessOutboxAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IOutboxProcessor>();
        var processed = await processor.ProcessPendingAsync();
        processed.Should().BeGreaterThan(0);
    }

    private sealed record PagedAuditEventsResponse(
        IReadOnlyList<AuditEventResponse> Items,
        int TotalCount,
        int Page,
        int PageSize);

    private sealed record AuditEventResponse(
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

    private sealed record SpaceDetailResponse(Guid Id, string Name);
}
