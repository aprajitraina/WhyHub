# WhyHub API — ASP.NET Core 10

Modular monolith backend using Clean Architecture, CQRS (MediatR), and vertical slices.

## Solution Structure

```
apps/api/
├── WhyHub.sln
├── Directory.Build.props      # Shared analyzers and build settings
├── src/
│   ├── WhyHub.SharedKernel/ # Result, Entity, Guard primitives
│   ├── WhyHub.Domain/       # Domain entities and rules (modules)
│   ├── WhyHub.Application/  # CQRS handlers, validators, behaviors
│   ├── WhyHub.Infrastructure/ # EF Core, Redis, MinIO, external clients
│   └── WhyHub.Api/          # Controllers, middleware, DI bootstrap
└── tests/
    ├── WhyHub.Domain.UnitTests/
    ├── WhyHub.Application.UnitTests/
    ├── WhyHub.Api.IntegrationTests/
    └── WhyHub.ArchitectureTests/
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (see `global.json`)
- Docker (optional, for dependencies)

## Run Locally

```bash
# Start dependencies
docker compose -f infra/docker/docker-compose.yml up -d postgres redis minio

# Run API
cd apps/api
dotnet run --project src/WhyHub.Api/WhyHub.Api.csproj
```

- Swagger: http://localhost:5080/swagger
- Health: http://localhost:5080/health
- Status: http://localhost:5080/api/v1/status

## Run Tests

```bash
cd apps/api
dotnet test
```

## Docker (full stack)

```bash
docker compose -f infra/docker/docker-compose.yml up --build
```

API available at http://localhost:8080

## Cross-Cutting (configured from day one)

| Concern | Implementation |
|---------|----------------|
| API versioning | Asp.Versioning (`/api/v1/`) |
| Rate limiting | Fixed window per IP |
| Health checks | `/health`, `/health/ready` |
| Logging | Serilog structured logging |
| Tracing | OpenTelemetry (console exporter) |
| Errors | RFC 7807 Problem Details |
| Analyzers | Microsoft.CodeAnalysis.NetAnalyzers |

## Module Layout (Vertical Slices)

Features are organized by bounded context inside `Application/`:

```
Application/
├── Auth/
├── Spaces/
├── Chat/
└── Health/          # example slice (Milestone 2)
```

Each module can be extracted to `services/` later without restructuring handlers.
