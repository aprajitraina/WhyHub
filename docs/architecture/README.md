# Architecture Overview

Quick reference for WhyHub system architecture. Full details in [Architecture.md](../Architecture.md).

## System Context

WhyHub is a secure collaborative platform combining workspace tools with blockchain-backed audit anchoring.

| Concern | Owner |
|---------|-------|
| Business logic | `apps/api` (ASP.NET Core) |
| User interface | `apps/web` (React) |
| Audit integrity | `apps/blockchain` (Rust) |
| Relational data | PostgreSQL |
| Real-time | SignalR + Redis |
| Files | MinIO |

## Diagrams

All Mermaid diagrams are maintained in [Architecture.md](../Architecture.md):

| Diagram | Purpose |
|---------|---------|
| High-Level Architecture | Services and data stores |
| Component Diagram | Internal module boundaries |
| Request Flow | Authenticated API call sequence |
| Authentication Flow | Login and token refresh |
| User Login Sequence | End-to-end login with validation |
| Audit Anchoring Flow | Outbox → blockchain pipeline |
| Deployment Diagram | Docker Compose (MVP) |
| Database ER Diagram | [DatabaseDesign.md](../database/DatabaseDesign.md) |

## Key Decisions

See [ADR Index](../adr/README.md):

1. Monorepo with `apps/`, `services/`, `packages/`
2. Blockchain v1 = audit anchoring only (no P2P)
3. CQRS + MediatR vertical slices
4. Space-scoped multi-tenancy
5. Four RBAC roles with permission-based extensibility
6. Outbox pattern for reliable audit anchoring
7. PostgreSQL as source of truth

## Bounded Contexts

```
Identity ──► Workspace ──► Collaboration (Chat, Notes, Tasks, Files)
                              │
                              ▼
                           Audit ──► Blockchain
```

## MVP Deployment

Single VM or developer machine running Docker Compose:

- nginx (TLS termination)
- api, web, blockchain containers
- postgres, redis, minio containers

## Next Steps

Proceed to **Milestone 2: Solution Architecture** — scaffold projects without business features.
