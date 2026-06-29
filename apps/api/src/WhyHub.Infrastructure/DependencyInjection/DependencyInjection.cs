namespace WhyHub.Infrastructure.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;
using WhyHub.Infrastructure.Health;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<PostgreSqlHealthCheck>("postgresql", tags: ["ready", "db"]);

        return services;
    }
}
