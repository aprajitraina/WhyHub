#!/usr/bin/env bash
set -euo pipefail

ENVIRONMENT="${1:-Development}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
API_DIR="$(cd "$SCRIPT_DIR/../apps/api" && pwd)"

export ASPNETCORE_ENVIRONMENT="$ENVIRONMENT"

dotnet ef database update \
  --project "$API_DIR/src/WhyHub.Infrastructure/WhyHub.Infrastructure.csproj" \
  --startup-project "$API_DIR/src/WhyHub.Api/WhyHub.Api.csproj"
