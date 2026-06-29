namespace WhyHub.Application.Health.Queries.GetHealthStatus;

using MediatR;

/// <summary>
/// Returns application health metadata for the status endpoint.
/// </summary>
public sealed record GetHealthStatusQuery : IRequest<HealthStatusDto>;

public sealed record HealthStatusDto(string Service, string Version, string Environment, DateTimeOffset Timestamp);

internal sealed class GetHealthStatusQueryHandler : IRequestHandler<GetHealthStatusQuery, HealthStatusDto>
{
    public Task<HealthStatusDto> Handle(GetHealthStatusQuery request, CancellationToken cancellationToken)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        var dto = new HealthStatusDto(
            Service: "WhyHub.Api",
            Version: typeof(GetHealthStatusQuery).Assembly.GetName().Version?.ToString() ?? "1.0.0",
            Environment: environment,
            Timestamp: DateTimeOffset.UtcNow);

        return Task.FromResult(dto);
    }
}
