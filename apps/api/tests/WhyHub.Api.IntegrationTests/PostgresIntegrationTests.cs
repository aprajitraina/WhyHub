namespace WhyHub.Api.IntegrationTests;

using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;
using Xunit;

public sealed class PostgresIntegrationTests : IAsyncLifetime
{
    private static readonly bool DockerAvailable = DockerTestHelper.IsDockerAvailable();

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("whyhub_test")
        .WithUsername("whyhub")
        .WithPassword("whyhub_test_password")
        .Build();

    private WebApplicationFactory<Program>? _factory;
    private HttpClient? _client;

    public async Task InitializeAsync()
    {
        if (!DockerAvailable)
        {
            return;
        }

        await _postgres.StartAsync();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ConnectionStrings:PostgreSql", _postgres.GetConnectionString());
                builder.UseSetting("ConnectionStrings:Redis", string.Empty);
                builder.UseSetting("ASPNETCORE_ENVIRONMENT", "Development");
            });

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        if (DockerAvailable)
        {
            await _postgres.DisposeAsync();
        }
    }

    [DockerFact]
    public async Task ReadyHealth_ShouldReturnOk_WhenPostgresIsAvailable()
    {
        var response = await _client!.GetAsync("/health/ready");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [DockerFact]
    public async Task Database_ShouldApplyMigrations_OnStartup()
    {
        var response = await _client!.GetAsync("/api/v1/status");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
