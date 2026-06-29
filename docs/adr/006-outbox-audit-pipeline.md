# ADR-006: Outbox Pattern for Audit Anchoring

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

Critical application actions must produce audit events anchored on the blockchain. The blockchain service may be slower or temporarily unavailable than the main API. We need reliable delivery without blocking user requests or losing audit records when failures occur.

## Decision

Implement the **Transactional Outbox Pattern**:

1. API handler commits business data + `audit_events` row in a single PostgreSQL transaction
2. Same transaction inserts row into `outbox_messages` with payload for blockchain
3. Background worker polls outbox, calls blockchain gRPC/REST API
4. On success: update `audit_events.chain_tx_id` and mark outbox row processed
5. On failure: increment retry count with exponential backoff; dead-letter after max retries

User receives API response **before** blockchain anchoring completes. Audit log shows "pending anchor" until worker succeeds.

## Alternatives Considered

### Synchronous blockchain call in handler

| Pros | Cons |
|------|------|
| Immediate consistency | Blocks user request |
| Simple flow | Cascading failures if chain is down |

**Rejected** — availability coupling.

### Fire-and-forget Task.Run

| Pros | Cons |
|------|------|
| Non-blocking | Lost messages on crash |
| No extra table | No retry semantics |

**Rejected** — not reliable.

### Message queue only (RabbitMQ, Kafka)

| Pros | Cons |
|------|------|
| Battle-tested delivery | Extra infrastructure for MVP |
| Decoupled | Dual-write problem without outbox |

**Deferred** — migrate outbox publisher to queue in scale phase while keeping outbox for atomicity.

### Domain events + MediatR notification only

| Pros | Cons |
|------|------|
| Clean domain | In-process only; lost on crash |
| | No transactional guarantee with DB |

**Rejected alone** — combine with outbox for durability.

## Pros and Cons

### Pros

- Atomic write: business data and outbox message succeed or fail together
- API remains fast and available when blockchain is degraded
- Retries handle transient blockchain failures
- Idempotent chain writes prevent duplicate anchors

### Cons

- Eventual consistency between audit log and chain
- Requires background worker process
- Outbox table needs monitoring and dead-letter handling

## Future Scalability

- Replace polling with PostgreSQL `LISTEN/NOTIFY` or logical replication
- Publish outbox messages to Kafka for multiple consumers (search indexing, notifications)
- Separate worker deployment in Kubernetes
- Metrics: outbox lag, retry rate, dead-letter count

## Related

- ADR-002 (Blockchain Audit Anchoring)
- [Architecture.md](../Architecture.md)
- [database/DatabaseDesign.md](../database/DatabaseDesign.md)
