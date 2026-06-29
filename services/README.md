# Services

Extractable microservices scaffolded for future scaling. Empty in MVP — logic lives in `apps/api` monolith initially.

| Service | Purpose | Extraction Trigger |
|---------|---------|-------------------|
| `notification/` | Email and in-app notifications | High notification volume |
| `search/` | Full-text search across Spaces | Elasticsearch needed |
| `file/` | Upload processing, virus scan, transcoding | Heavy file workloads |

See [docs/adr/001-monorepo-structure.md](../docs/adr/001-monorepo-structure.md).
