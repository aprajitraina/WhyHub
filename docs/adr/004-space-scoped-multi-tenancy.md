# ADR-004: Space-Scoped Multi-Tenancy

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

WhyHub users own private workspaces and invite collaborators. All collaborative data (chat, notes, tasks, files) must be isolated so one Space cannot access another's data. We need a tenancy model that is secure by default and enforceable at the data access layer.

## Decision

**Space is the tenancy boundary.** Every collaborative entity includes a `space_id` foreign key. Access requires:

1. Valid JWT (authenticated user)
2. Active `space_members` row for the target Space
3. Role with sufficient permission for the action

There is no global shared content between Spaces in MVP.

### Enforcement

| Layer | Mechanism |
|-------|-----------|
| Application | `IAuthorizationService.RequirePermission(spaceId, permission)` |
| Persistence | Repository methods require `spaceId`; queries always filter |
| SignalR | Hub group join validates membership |
| API routes | `/spaces/{spaceId}/...` path parameter |

### Space ownership

- One `Owner` per Space (FK on `spaces.owner_id`)
- Owner cannot be removed without ownership transfer
- Deleting a Space cascades soft-delete to child entities

## Alternatives Considered

### User-scoped tenancy (no Spaces)

| Pros | Cons |
|------|------|
| Simpler model | No collaboration boundary |
| Fewer tables | Does not match product vision |

**Rejected** — collaboration is core.

### Organization → Team → Space hierarchy

| Pros | Cons |
|------|------|
| Enterprise familiar | Over-engineered for MVP |
| Billing per org | Delays launch |

**Deferred** — add Organization layer post-MVP if needed.

### Row-Level Security (PostgreSQL RLS) only

| Pros | Cons |
|------|------|
| DB-enforced isolation | Hard to debug |
| Defense in depth | EF Core + RLS complexity |

**Partial** — may add RLS as defense-in-depth in production; application layer is primary.

### Schema-per-tenant

| Pros | Cons |
|------|------|
| Strong isolation | Migration nightmare at scale |
| | Connection pool exhaustion |

**Rejected** — shared schema with `space_id` is standard for this scale.

## Pros and Cons

### Pros

- Simple mental model for users and developers
- Single database, single migration path
- RBAC naturally scoped per Space
- Queries are straightforward with proper indexes

### Cons

- Risk of missed `space_id` filter (mitigate with tests and code review)
- No cross-space search without explicit user permission model
- Large Spaces may need partitioning strategies later

## Future Scalability

- **Organizations** — `organization_id` on Spaces for billing and SSO
- **Cross-space sharing** — explicit share links with expiring tokens
- **Sharding** — shard by `space_id` if single DB exceeds capacity
- **RLS policies** — `USING (space_id IN (SELECT ...))` as safety net
- **Search service** — index with `space_id` filter on every query

## Related

- [database/DatabaseDesign.md](../database/DatabaseDesign.md)
- ADR-005 (RBAC)
- [Security.md](../Security.md)
