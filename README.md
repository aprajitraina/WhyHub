# WhyHub

A secure collaborative platform where every user owns a private digital space.

WhyHub combines workspace collaboration (notes, files, tasks, chat) with cryptographic audit anchoring so users can own, share, and verify their data.

## Vision

Build a production-quality platform that demonstrates senior-level engineering across:

- Clean Architecture and Domain-Driven Design
- Real-time collaboration (SignalR)
- Object storage and encryption (MinIO)
- Audit anchoring via a dedicated blockchain service (Rust)
- Cloud-native operations (Docker, CI/CD, observability)

## Repository Structure

```
WhyHub/
├── apps/                   # Deployable applications
│   ├── api/                # ASP.NET Core Web API
│   ├── web/                # React web client
│   ├── mobile/             # React Native client (later)
│   └── blockchain/         # Rust audit-anchoring service
├── services/               # Extractable microservices (future)
│   ├── notification/
│   ├── search/
│   └── file/
├── packages/               # Shared libraries
│   ├── shared/
│   ├── ui/
│   └── contracts/          # OpenAPI / shared DTOs
├── infra/                  # Infrastructure as code
│   ├── docker/
│   ├── kubernetes/
│   └── terraform/
├── docs/                   # Architecture and standards
├── scripts/                # Developer tooling
└── .github/                # CI/CD and templates
```

## Documentation

| Document | Description |
|----------|-------------|
| [Vision](docs/Vision.md) | Product vision and goals |
| [Requirements](docs/Requirements.md) | Functional and non-functional requirements |
| [Architecture](docs/Architecture.md) | System architecture and diagrams |
| [Tech Stack](docs/TechStack.md) | Technology choices and rationale |
| [Security](docs/Security.md) | Security model and controls |
| [Database Design](docs/DatabaseDesign.md) | Schema and data model |
| [API Standards](docs/APIStandards.md) | REST conventions and contracts |
| [Coding Standards](docs/CodingStandards.md) | Language and style guidelines |
| [Development Workflow](docs/DevelopmentWorkflow.md) | Branching, commits, PR process |
| [Roadmap](docs/Roadmap.md) | Milestone plan |

Architecture Decision Records live in [`docs/adr/`](docs/adr/).

## MVP Scope

**In scope (v1):**

- User authentication (JWT + refresh tokens)
- Private workspaces (Spaces) with RBAC
- Real-time chat, notes, tasks, and files
- Audit anchoring blockchain (hashing, signing, blocks — no P2P/consensus)
- Docker-based local development
- CI/CD with GitHub Actions

**Deferred to later milestones:**

- P2P networking and multi-node consensus
- Smart contracts and token system
- Kubernetes production deployment
- Mobile app (React Native)
- MFA and advanced admin analytics

## Getting Started

### Full stack (Docker)

```bash
# Requires Docker Desktop
./scripts/docker-up.sh          # Linux/macOS
./scripts/docker-up.ps1         # Windows

# Or:
docker compose -f infra/docker/docker-compose.yml --env-file infra/docker/.env up --build
```

| Service | URL |
|---------|-----|
| Web | http://localhost:3000 |
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |

Copy `infra/docker/.env.example` to `infra/docker/.env` to customize ports and secrets.

### Native development (API + web on host)

```bash
# Start infrastructure dependencies
docker compose -f infra/docker/docker-compose.yml up -d postgres redis minio blockchain

# Run API
cd apps/api
dotnet run --project src/WhyHub.Api/WhyHub.Api.csproj

# Run web (separate terminal)
cd apps/web
npm run dev

# Run tests
cd apps/api
dotnet test WhyHub.slnx
```

- API (local): http://localhost:5080
- Web (local): http://localhost:5173
- Swagger: http://localhost:5080/swagger
- Health: http://localhost:5080/health

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for branching strategy, commit conventions, and pull request guidelines.

## License

[MIT](LICENSE)
