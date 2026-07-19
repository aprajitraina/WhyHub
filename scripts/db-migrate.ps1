param(
    [string]$Environment = "Development"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$solutionRoot = Join-Path $repoRoot "apps\api"

Push-Location $solutionRoot

try {
    $env:ASPNETCORE_ENVIRONMENT = $Environment
    dotnet ef database update `
        --project src/WhyHub.Infrastructure/WhyHub.Infrastructure.csproj `
        --startup-project src/WhyHub.Api/WhyHub.Api.csproj
}
finally {
    Pop-Location
}
