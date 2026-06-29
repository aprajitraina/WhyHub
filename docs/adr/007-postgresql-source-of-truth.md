# ADR-007: PostgreSQL as Source of Truth

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

WhyHub uses both PostgreSQL and a blockchain service. We must define which system owns authoritative application state to avoid split-brain, conflicting updates, and query complexity.

## Decision

**PostgreSQL is the sole source of truth** for all application data:

- Users, Spaces, members, chat, notes, tasks, files metadata
- Audit event records (with optional `chain_tx_id` once anchored)
- Sessions, invitations, settings

The **blockchain service** stores:

- Blocks and transactions (hash, signature, timestamp, metadata pointer)
- Wallet public keys
- Integrity chain linkage

The blockchain does **not** store full message content, file blobs, or note bodies. It stores **content hashes** and references for verification.

### Read path

- All UI and API reads come from PostgreSQL (and MinIO for blobs)
- Verification reads chain via Explorer API to compare hashes

### Write path

- All mutations go to PostgreSQL first
- Audit anchoring is async via outbox (ADR-006)

## Alternatives Considered

### Blockchain as primary database

| Pros | Cons |
|------|------|
| Immutable by default | Poor query performance |
| Marketing appeal | Impossible mutations for edits |

**Rejected** — users need to edit notes and tasks.

### Dual-write to PostgreSQL and blockchain synchronously

| Pros | Cons |
|------|------|
| Strong consistency | Availability coupling |
| | Complex rollback on partial failure |

**Rejected** — outbox pattern preferred.

### CQRS with chain as read model

| Pros | Cons |
|------|------|
| Chain optimized for audit reads | Rebuild complexity |
| | Overkill for MVP |

**Deferred** — explorer can cache chain reads separately.

## Pros and Cons

### Pros

- Standard relational queries for all features
- EF Core migrations for schema evolution
- Blockchain failure does not block core product
- Clear developer mental model

### Cons

- Two systems to operate
- Brief window where audit is unanchored
- Trust model in v1: operator controls both DB and chain node

## Future Scalability

- Read replicas for PostgreSQL reporting load
- Periodic Merkle root publication to external chain for independent verification
- Multi-node blockchain with consensus still does not replace PostgreSQL for app data
- Event sourcing for specific aggregates if replay becomes valuable

## Related

- ADR-002 (Blockchain Audit Anchoring)
- ADR-006 (Outbox Pattern)
- [database/DatabaseDesign.md](../database/DatabaseDesign.md)
