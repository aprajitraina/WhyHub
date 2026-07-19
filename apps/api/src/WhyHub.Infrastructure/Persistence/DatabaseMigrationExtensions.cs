namespace WhyHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

internal static partial class MigrationLogs
{
    [LoggerMessage(
        EventId = 2000,
        Level = LogLevel.Information,
        Message = "Applying {Count} pending database migration(s)")]
    public static partial void ApplyingMigrations(ILogger logger, int count);

    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Error,
        Message = "An error occurred while applying database migrations")]
    public static partial void MigrationFailed(ILogger logger, Exception exception);
}

public static class DatabaseMigrationExtensions
{
    public static async Task ApplyMigrationsAsync(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            var dbContext = services.GetRequiredService<ApplicationDbContext>();

            if (!dbContext.Database.IsRelational())
            {
                return;
            }

            var pending = await dbContext.Database.GetPendingMigrationsAsync();

            if (pending.Any())
            {
                MigrationLogs.ApplyingMigrations(logger, pending.Count());
                await dbContext.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            MigrationLogs.MigrationFailed(logger, ex);
            throw;
        }
    }
}
