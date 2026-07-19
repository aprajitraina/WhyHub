# Infrastructure

| Directory | Purpose | Milestone |
|-----------|---------|-----------|
| `docker/` | Docker Compose for local dev | M14 |
| `kubernetes/` | K8s manifests / Helm | M16 |
| `terraform/` | Cloud infrastructure | M18 |

## Full Local Stack (M14)

**Prerequisites:** Docker Desktop (or Docker Engine + Compose v2)

```bash
# One command (creates infra/docker/.env from .env.example on first run)
./scripts/docker-up.sh

# Windows PowerShell
./scripts/docker-up.ps1
```

Or manually:

```bash
cp infra/docker/.env.example infra/docker/.env   # optional; defaults work
docker compose -f infra/docker/docker-compose.yml --env-file infra/docker/.env up --build
```

| Service | URL |
|---------|-----|
| Web | http://localhost:3000 |
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| Blockchain | http://localhost:8081/health |
| MinIO console | http://localhost:9001 |

### Dependencies only (native API/web dev)

```bash
docker compose -f infra/docker/docker-compose.yml up -d postgres redis minio blockchain
```

Then run `dotnet run` in `apps/api` and `npm run dev` in `apps/web`.

### Configuration

Copy `infra/docker/.env.example` to `infra/docker/.env` to customize ports and secrets. See variable comments in the example file.

Optional override file: copy `docker-compose.override.yml.example` to `docker-compose.override.yml`.
