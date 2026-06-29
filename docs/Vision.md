# WhyHub Vision

## Purpose

WhyHub exists to give individuals and teams a **single, secure platform** where they own their digital workspace and can prove the integrity of important actions over time.

Today, collaboration is fragmented across chat apps, file stores, note tools, and task boards. Data lives on vendor infrastructure with limited transparency. Audit trails are internal database logs that users cannot independently verify.

WhyHub addresses this by unifying collaboration inside **user-owned Spaces** and anchoring critical events to an **immutable audit chain**.

## Problem Statement

| Pain Point | Current State | WhyHub Approach |
|------------|---------------|-----------------|
| Tool fragmentation | Users switch between 4–6 apps | One Space for chat, files, notes, tasks |
| Data ownership | Vendor-controlled storage | User-owned Spaces with explicit permissions |
| Trust in audit logs | Opaque, mutable server logs | Cryptographic hashes anchored on audit blockchain |
| Permission complexity | Inconsistent across tools | Unified RBAC per Space |
| Portfolio depth | Tutorial apps lack real architecture | Production patterns: DDD, CQRS, observability |

## Product Vision

> Every user has a private digital space they control. They invite collaborators, work together in real time, and retain cryptographic proof that their audit history has not been tampered with.

### Core Principles

1. **Privacy by default** — Spaces are private until explicitly shared
2. **Least privilege** — RBAC enforced at every API boundary
3. **Verifiability** — Important actions produce auditable, hash-anchored records
4. **Incremental complexity** — MVP ships fast; P2P consensus and smart contracts come later
5. **Engineering excellence** — Code quality suitable for production, not demos

## Target Users

### Primary (MVP)

- **Individual professionals** — consultants, developers, creators managing personal workspaces
- **Small teams (2–20)** — startups and project groups needing unified collaboration

### Secondary (Future)

- **Compliance-conscious teams** — need verifiable audit trails
- **Power users** — want data portability and wallet-linked identity

## Value Proposition

| Stakeholder | Value |
|-------------|-------|
| End user | One app for workspace collaboration with clear ownership |
| Team lead | Simple RBAC, invite flow, activity visibility |
| Security reviewer | JWT auth, encryption, audit anchoring, rate limiting |
| Hiring manager / interviewer | Demonstrates full-stack, distributed systems, and blockchain fundamentals |

## MVP vs. Full Vision

### MVP (Milestones 1–15)

- Web application (React)
- ASP.NET Core API with Clean Architecture
- PostgreSQL, Redis, MinIO
- Real-time chat via SignalR
- Notes, tasks, files within Spaces
- Audit-anchoring blockchain (Rust): wallets, signing, blocks, explorer API
- Docker Compose for local development
- GitHub Actions CI/CD

### Full Vision (Post-MVP)

- React Native mobile app
- P2P multi-node blockchain with consensus
- Smart contract foundation
- Dedicated notification and search microservices
- Kubernetes deployment with Terraform
- Full observability stack (OpenTelemetry, Prometheus, Grafana)
- MFA, advanced admin analytics, custom RBAC roles

## Success Criteria

### Technical

- API p95 latency &lt; 200ms for standard CRUD (excluding file upload)
- 99.9% uptime target for production deployment
- All critical write operations produce audit events
- Zero secrets in source control

### Product

- User can register, create a Space, invite a member, and collaborate on chat/notes/tasks/files
- User can view audit history and verify hashes via explorer API
- RBAC correctly prevents unauthorized access in integration tests

### Portfolio

- Clear architecture documentation with ADRs
- Demonstrates senior-level backend design decisions
- Runnable locally via Docker Compose
- Meaningful test coverage on auth, spaces, and audit pipeline

## Non-Goals (MVP)

- Public blockchain with mining or token economics
- P2P networking between blockchain nodes
- Full end-to-end encryption for chat (planned incrementally for files)
- Enterprise SSO (SAML/OIDC) — future milestone
- Multi-region active-active deployment

## Guiding Architectural Values

1. **Bounded contexts** — Spaces, Auth, Chat, Files, Audit are separate vertical slices
2. **Source of truth** — PostgreSQL owns relational data; blockchain owns integrity proofs
3. **Fail secure** — Deny by default on authorization failures
4. **Observable** — Structured logging and tracing from Milestone 3 onward
5. **Evolvable RBAC** — Four fixed roles now; permission engine extensible later

## Related Documents

- [Requirements.md](Requirements.md)
- [Architecture.md](Architecture.md)
- [Roadmap.md](Roadmap.md)
