#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
COMPOSE_FILE="$ROOT/infra/docker/docker-compose.yml"
ENV_FILE="$ROOT/infra/docker/.env"
ENV_EXAMPLE="$ROOT/infra/docker/.env.example"

if [ ! -f "$ENV_FILE" ]; then
  cp "$ENV_EXAMPLE" "$ENV_FILE"
  echo "Created infra/docker/.env from .env.example"
fi

exec docker compose -f "$COMPOSE_FILE" --env-file "$ENV_FILE" up --build "$@"
