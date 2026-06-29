# Infrastructure

| Directory | Purpose | Milestone |
|-----------|---------|-----------|
| `docker/` | Docker Compose for local dev | M14 |
| `kubernetes/` | K8s manifests / Helm | M16 |
| `terraform/` | Cloud infrastructure | M18 |

## Local Development (Coming M14)

```bash
docker compose -f infra/docker/docker-compose.yml up -d
```
