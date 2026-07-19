namespace WhyHub.Api.IntegrationTests;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WhyHub.Application.Common.Interfaces;

/// <summary>
/// Test host without external infrastructure dependencies.
/// </summary>
public sealed class WhyHubWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"WhyHubTests_{Guid.NewGuid():N}";

    public TestEmailSender EmailSender { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:PostgreSql", string.Empty);
        builder.UseSetting("ConnectionStrings:Redis", string.Empty);
        builder.UseSetting("Storage:Endpoint", string.Empty);
        builder.UseSetting("Database:InMemoryName", _databaseName);
        builder.UseSetting("FileEncryption:MasterKey", "TEST_ONLY_FILE_ENCRYPTION_KEY_32CH!");
        builder.UseSetting("Blockchain:Endpoint", string.Empty);
        builder.UseSetting("Blockchain:PollIntervalSeconds", "1");
        builder.UseSetting("ASPNETCORE_ENVIRONMENT", "Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton(EmailSender);
            services.AddSingleton<IEmailSender>(sp => sp.GetRequiredService<TestEmailSender>());
        });
    }
}
