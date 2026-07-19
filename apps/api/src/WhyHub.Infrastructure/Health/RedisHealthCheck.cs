namespace WhyHub.Infrastructure.Health;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

/// <summary>
/// Verifies Redis connectivity when a connection string is configured.
/// </summary>
public sealed class RedisHealthCheck : IHealthCheck
{
    private readonly string? _connectionString;

    public RedisHealthCheck(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("Redis");

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            return HealthCheckResult.Degraded("Redis connection string is not configured.");
        }

        try
        {
            using var connection = await ConnectionMultiplexer.ConnectAsync(_connectionString);
            var database = connection.GetDatabase();
            _ = await database.PingAsync();
            return HealthCheckResult.Healthy("Redis connection succeeded.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Redis connection failed.", ex);
        }
    }
}
