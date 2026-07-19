$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot
$ComposeFile = Join-Path $Root "infra/docker/docker-compose.yml"
$EnvFile = Join-Path $Root "infra/docker/.env"
$EnvExample = Join-Path $Root "infra/docker/.env.example"

if (-not (Test-Path $EnvFile)) {
    Copy-Item $EnvExample $EnvFile
    Write-Host "Created infra/docker/.env from .env.example"
}

docker compose -f $ComposeFile --env-file $EnvFile up --build @args
