namespace WhyHub.Api;

using System.Globalization;
using Serilog;
using WhyHub.Api.Extensions;
using WhyHub.Api.Middleware;
using WhyHub.Application.DependencyInjection;
using WhyHub.Infrastructure.DependencyInjection;
using WhyHub.Infrastructure.Persistence;

public class Program
{
    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
            .CreateBootstrapLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, services, configuration) => configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture));

            builder.Services
                .AddApplication()
                .AddInfrastructure(builder.Configuration)
                .AddApiServices(builder.Configuration)
                .AddWhyHubAuthentication(builder.Configuration)
                .AddWhyHubSignalR(builder.Configuration)
                .AddWhyHubOpenTelemetry(builder.Configuration);

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                await app.ApplyMigrationsAsync();
            }

            app.UseSerilogRequestLogging();
            app.UseMiddleware<CorrelationIdMiddleware>();
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("WebClient");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRateLimiter();
            app.MapControllers();
            app.MapWhyHubHubs();
            app.MapHealthChecks("/health");
            app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready"),
            });

            await app.RunAsync();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            throw;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
