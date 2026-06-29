namespace WhyHub.Api.IntegrationTests;

using Microsoft.AspNetCore.Mvc.Testing;

/// <summary>
/// Test host without external infrastructure dependencies.
/// </summary>
public sealed class WhyHubWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:PostgreSql", string.Empty);
    }
}
