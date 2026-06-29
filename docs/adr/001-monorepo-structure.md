# ADR-001: Monorepo Structure

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

WhyHub comprises multiple deployable applications (API, web, mobile, blockchain), potential future microservices, shared packages, and infrastructure code. We need a repository structure that supports independent development, clear boundaries, and portfolio demonstration without premature operational complexity.

## Decision

Adopt a **monorepo** with the following top-level layout:

```
WhyHub/
├── apps/           # Deployable applications
├── services/       # Extractable microservices (scaffolded, empty in MVP)
├── packages/       # Shared libraries and contracts
├── infra/          # Docker, Kubernetes, Terraform
├── docs/           # Architecture and standards
├── scripts/        # Developer tooling
└── .github/        # CI/CD and templates
```

Applications live in `apps/`:

- `api` — ASP.NET Core Web API
- `web` — React SPA
- `mobile` — React Native (future)
- `blockchain` — Rust audit-anchoring service

Future extractions target `services/` (notification, search, file).

## Alternatives Considered

### Polyrepo (separate repositories per service)

| Pros | Cons |
|------|------|
| Independent versioning and deploy | Cross-repo coordination overhead |
| Smaller clone sizes | Shared contract sync is painful |
| Team autonomy | Harder for solo/small team portfolio |

**Rejected** — coordination cost outweighs benefits at current team size.

### Monolith folder without `apps/` / `services/` split

| Pros | Cons |
|------|------|
| Simpler initial tree | No clear extraction path |
| Less nesting | Mixes deployable units with shared libs |

**Rejected** — does not communicate service boundaries.

### Nx/Turborepo managed monorepo

| Pros | Cons |
|------|------|
| Build caching, dependency graph | Additional tooling complexity for MVP |
| Task orchestration | .NET + Rust + React needs custom config |

**Deferred** — may adopt in Milestone 15 if build times justify it.

## Pros and Cons

### Pros

- Single PR can update API contract and web client together
- Unified documentation and ADRs
- One CI pipeline with path filters
- Clear mental model: `apps` = deploy, `packages` = share, `services` = future extract

### Cons

- Larger repository clone
- Requires discipline to enforce module boundaries
- CI must use path filters to avoid building everything on every change

## Future Scalability

- Extract `services/file` when upload traffic warrants independent scaling
- `packages/contracts` publishes OpenAPI-generated npm and NuGet packages
- GitHub Actions path filters: only build `apps/api` when `apps/api/**` changes
- Consider Nx or `dotnet` + `cargo` workspace tooling when build times exceed 10 minutes

## Related

- [Architecture.md](../Architecture.md)
- [Roadmap.md](../Roadmap.md)
