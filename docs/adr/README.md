# ADR Index

Architecture Decision Records (ADRs) document significant technical decisions for WhyHub.

## Format

Each ADR includes:

- **Status** — Proposed, Accepted, Deprecated, Superseded
- **Context** — Problem being solved
- **Decision** — What we chose
- **Alternatives considered**
- **Pros and cons**
- **Future scalability**

## Records

| ADR | Title | Status |
|-----|-------|--------|
| [001](001-monorepo-structure.md) | Monorepo Structure | Accepted |
| [002](002-blockchain-audit-anchoring.md) | Blockchain as Audit Anchoring Layer (v1) | Accepted |
| [003](003-cqrs-vertical-slices.md) | CQRS with MediatR and Vertical Slices | Accepted |
| [004](004-space-scoped-multi-tenancy.md) | Space-Scoped Multi-Tenancy | Accepted |
| [005](005-rbac-extensible-roles.md) | Four Fixed RBAC Roles with Extensibility | Accepted |
| [006](006-outbox-audit-pipeline.md) | Outbox Pattern for Audit Anchoring | Accepted |
| [007](007-postgresql-source-of-truth.md) | PostgreSQL as Source of Truth | Accepted |

## Creating New ADRs

1. Copy template from any existing ADR
2. Number sequentially: `NNN-short-title.md`
3. Set status to `Proposed`
4. Open PR for review before implementation
5. Update status to `Accepted` on merge
