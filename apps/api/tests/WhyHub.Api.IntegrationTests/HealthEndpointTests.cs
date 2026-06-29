namespace WhyHub.Api.IntegrationTests;

using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

public class HealthEndpointTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WhyHubWebApplicationFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Status_ShouldReturnServiceMetadata()
    {
        var response = await _client.GetAsync("/api/v1/status");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("WhyHub.Api");
    }

    [Fact]
    public async Task Response_ShouldIncludeCorrelationIdHeader()
    {
        var response = await _client.GetAsync("/api/v1/status");

        response.Headers.Should().ContainKey("X-Correlation-Id");
    }
}
