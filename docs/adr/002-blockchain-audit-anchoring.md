# ADR-002: Blockchain as Audit Anchoring Layer (v1)

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

WhyHub promises verifiable audit history and user data ownership. We need a blockchain component that demonstrates cryptographic fundamentals without the multi-month effort of building a full distributed consensus network.

## Decision

Implement a **dedicated Rust blockchain service** scoped to **audit anchoring only** in v1:

### In scope (v1)

- Wallet generation (Ed25519 key pairs)
- Digital signatures on audit transactions
- SHA-256 transaction and block hashing
- Immutable append-only block chain
- Block creation and validation (hash chain integrity)
- Explorer REST/gRPC API for read and verification

### Explicitly out of scope (v1)

- P2P networking between nodes
- Mining or proof-of-work
- Consensus algorithms (Raft, PoS, etc.)
- Smart contracts
- Token economics
- Multi-node synchronization

v1 operates as a **single trusted anchoring node** operated alongside the API. The API remains the source of business truth; the chain stores **hashes and proofs**, not full application records.

## Alternatives Considered

### Append-only audit table in PostgreSQL only

| Pros | Cons |
|------|------|
| Simple | DBA can mutate rows |
| No extra service | No independent verifiability |
| Fast to build | Weak portfolio blockchain story |

**Rejected** — does not meet verifiability goal.

### Public blockchain (Ethereum, Polygon)

| Pros | Cons |
|------|------|
| Real decentralized network | Gas costs, latency, complexity |
| Credibility | Overkill for audit logs |

**Rejected** — operational and cost burden for MVP.

### Blockchain logic inside ASP.NET API

| Pros | Cons |
|------|------|
| Single deploy | Mixes concerns |
| One language | Weaker systems programming demonstration |

**Rejected** — crypto belongs in isolated Rust service.

### Full P2P blockchain from day one

| Pros | Cons |
|------|------|
| Impressive portfolio piece | 3–6 month scope explosion |
| True decentralization | Distraction from core product features |

**Deferred** — post-MVP milestone.

## Pros and Cons

### Pros

- Bounded scope deliverable in one milestone
- Rust demonstrates memory-safe crypto implementation
- Independent service can evolve to multi-node later
- Clear separation: PostgreSQL = data, chain = integrity

### Cons

- Single node is not truly decentralized in v1
- Additional operational component
- Async anchoring means brief window before hash appears on chain

## Future Scalability

1. **Multi-node** — Add P2P gossip and Raft consensus for block agreement
2. **User-signed transactions** — Users sign audit events with their wallet key
3. **Smart contracts** — WASM runtime for programmable space rules
4. **External anchoring** — Periodically anchor Merkle root to public chain for third-party verifiability
5. **Pluggable storage** — Block store trait allows RocksDB, PostgreSQL, or S3 backend

## Related

- [Security.md](../Security.md)
- [Architecture.md](../Architecture.md)
- ADR-006 (Outbox Pattern)
- ADR-007 (PostgreSQL Source of Truth)
