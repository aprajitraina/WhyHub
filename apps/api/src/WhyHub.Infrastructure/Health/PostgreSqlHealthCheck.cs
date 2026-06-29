namespace WhyHub.Infrastructure.Health;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

/// <summary>
/// Verifies PostgreSQL connectivity when a connection string is configured.
/// </summary>
public sealed class PostgreSqlHealthCheck : IHealthCheck
{
    private readonly string? _connectionString;

    public PostgreSqlHealthCheck(IConfiguration configuration) =>
        _connectionString = configuration.GetConnectionString("PostgreSql");

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            return HealthCheckResult.Degraded("PostgreSQL connection string is not configured.");
        }

        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            return HealthCheckResult.Healthy("PostgreSQL connection succeeded.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("PostgreSQL connection failed.", ex);
        }
    }
}
