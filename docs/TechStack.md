# WhyHub Technology Stack

This document describes the technologies used in WhyHub, why each was chosen, alternatives considered, and scalability notes.

---

## Overview

| Layer | Technology | Version Target |
|-------|------------|----------------|
| Web Client | React + TypeScript + Vite | React 19, Vite 6 |
| Mobile (future) | React Native | Latest stable |
| API | ASP.NET Core | .NET 10 (LTS) |
| Blockchain | Rust | Edition 2021 |
| Database | PostgreSQL | 16+ |
| Cache | Redis | 7+ |
| Object Storage | MinIO | Latest stable |
| Containers | Docker + Compose | — |
| CI/CD | GitHub Actions | — |
| Observability | OpenTelemetry, Prometheus, Grafana, Serilog | — |

---

## Frontend — React + TypeScript + Vite

### Why chosen

- Large ecosystem and hiring familiarity
- TypeScript catches integration errors with API contracts early
- Vite provides fast HMR and lean production builds
- React Query handles server state, caching, and optimistic updates well

### Alternatives considered

| Alternative | Pros | Cons | Decision |
|-------------|------|------|----------|
| Next.js | SSR, routing built-in | Overkill for SPA MVP; adds complexity | Defer; use Vite SPA |
| Angular | Enterprise structure | Heavier; steeper learning curve for contributors | Rejected |
| Blazor WASM | Shared C# with backend | Smaller ecosystem for rich UI | Rejected |

### Scalability

- Code-split by route and feature (`features/` vertical slices)
- Shared UI in `packages/ui` for web + future component reuse
- OpenAPI-generated types in `packages/contracts`

---

## Styling — Tailwind CSS

### Why chosen

- Utility-first speeds consistent UI development
- Small bundle with purging
- Pairs well with headless component libraries

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| CSS Modules | More boilerplate per component |
| Styled Components | Runtime cost; less aligned with design tokens |
| MUI / Chakra | Good for speed; Tailwind chosen for customization control |

### Scalability

- Design tokens in `packages/ui`
- Dark mode via CSS variables + Tailwind config

---

## State Management — React Query + React Router

### Why chosen

- React Query is the industry standard for server state
- React Router v7 for declarative routing
- Minimal client state (prefer server as source of truth)

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| Redux Toolkit | Unnecessary for server-heavy app |
| Zustand | Use sparingly for pure UI state only |

---

## Backend — ASP.NET Core 10 (LTS)

### Why chosen

- First-class support for Web API, SignalR, EF Core, and DI
- Strong typing and performance
- Excellent fit for Clean Architecture and CQRS with MediatR
- Built-in health checks, rate limiting, and OpenTelemetry integration

### Alternatives considered

| Alternative | Pros | Cons | Decision |
|-------------|------|------|----------|
| Node.js (NestJS) | JS full-stack | Weaker typing discipline at scale | Rejected |
| Go (Fiber/Gin) | Performance | Less mature ORM/SignalR equivalent | Rejected |
| Java (Spring Boot) | Enterprise proven | Heavier for solo/small team MVP | Rejected |

### Scalability

- Stateless API instances behind load balancer
- MediatR pipeline behaviors for cross-cutting concerns
- Vertical slice organization per bounded context

### Key libraries

| Library | Purpose |
|---------|---------|
| MediatR | CQRS command/query dispatch |
| FluentValidation | Input validation |
| EF Core | ORM and migrations |
| Serilog | Structured logging |
| Swashbuckle | OpenAPI/Swagger |

---

## Real-Time — SignalR

### Why chosen

- Native ASP.NET integration
- WebSocket with automatic fallback
- Redis backplane for horizontal scale

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| Socket.io | Requires Node or separate service |
| Raw WebSockets | Reinventing reconnection and groups |

---

## Database — PostgreSQL

### Why chosen

- ACID compliance for relational workspace data
- JSONB for flexible metadata
- Strong EF Core provider
- Mature replication and backup tooling

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| SQL Server | Licensing cost for portfolio/hosting |
| MySQL | Weaker JSON support |
| MongoDB | Poor fit for relational RBAC and audit joins |

### Scalability

- Read replicas post-MVP
- Partitioning audit tables by time if volume grows
- Connection pooling via Npgsql

---

## Cache — Redis

### Why chosen

- Session and refresh token blocklist
- SignalR backplane
- Rate limiting counters
- Distributed cache for hot queries

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| In-memory only | Breaks multi-instance deployment |
| Memcached | No pub/sub for SignalR backplane |

---

## Object Storage — MinIO

### Why chosen

- S3-compatible API (portable to AWS S3, Azure Blob, GCS)
- Self-hosted for local dev and portfolio demos
- Supports server-side encryption

### Alternatives considered

| Alternative | Decision |
|-------------|----------|
| Local filesystem | Not production-viable; no versioning API |
| Azure Blob direct | Cloud lock-in for local dev |

### Scalability

- Extract to `services/file` microservice when upload traffic grows
- CDN in front of public assets post-MVP

---

## Blockchain — Rust

### Why chosen

- Memory safety and performance for cryptographic operations
- Strong ecosystem: `ring`, `ed25519-dalek`, `sha2`, `serde`
- Demonstrates systems programming skills for portfolio
- v1 scope is bounded (audit anchoring, not full P2P node)

### Alternatives considered

| Alternative | Pros | Cons | Decision |
|-------------|------|------|----------|
| Blockchain in C# | Single language | Less compelling for crypto portfolio story | Rejected |
| External chain (Ethereum) | Real network | Cost, complexity, overkill for audit logs | Rejected |
| Append-only DB only | Simple | No independent verifiability | Rejected |

### v1 responsibilities

- Wallet generation (Ed25519)
- Transaction hashing (SHA-256)
- Digital signatures
- Block creation and validation
- Explorer REST/gRPC API

### Deferred

- P2P networking
- Consensus (PoW, PoS, Raft)
- Smart contracts
- Multi-node sync

### Scalability

- Single-node v1; design block store behind trait for pluggable backends
- Batch block creation to reduce write amplification

---

## API Communication

| Integration | Protocol |
|-------------|----------|
| Web/Mobile → API | REST (HTTPS) + SignalR (WSS) |
| API → Blockchain | gRPC (preferred) or REST |
| API → Notification service (future) | Message queue or HTTP |

---

## DevOps

### Docker + Docker Compose

- Local development parity
- Services: API, web, PostgreSQL, Redis, MinIO, blockchain, (later) Prometheus/Grafana

### GitHub Actions

- Build, test, lint on every PR
- Docker image publish on merge to `main`
- Security scanning (dependabot, Trivy) in later milestone

### Kubernetes + Terraform (post-MVP)

- EKS/AKS/GKE deployment
- Infrastructure as code for reproducible environments

---

## Monitoring

| Tool | Role |
|------|------|
| Serilog | Application logging |
| OpenTelemetry | Traces and metrics export |
| Prometheus | Metrics collection |
| Grafana | Dashboards and alerting |

---

## Security Stack

| Concern | Technology |
|---------|------------|
| Authentication | JWT (access) + opaque refresh tokens |
| Password hashing | Argon2id |
| Encryption at rest | AES-256 (files); PostgreSQL TDE optional post-MVP |
| Signing | Ed25519 (blockchain audit txs) |
| TLS | Reverse proxy (nginx/Traefik) or cloud LB |

See [Security.md](Security.md).

---

## Related Documents

- [Architecture.md](Architecture.md)
- [APIStandards.md](APIStandards.md)
- [DevelopmentWorkflow.md](DevelopmentWorkflow.md)
