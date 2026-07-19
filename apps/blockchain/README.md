# Blockchain Service

Rust audit-anchoring service for WhyHub.

**Status:** Implemented (Milestone 11)

## v1 Scope

- Ed25519 service wallet signing
- SHA-256 transaction and block hashing
- Immutable append-only hash chain
- REST API for anchoring and verification

**Out of scope v1:** P2P, consensus, smart contracts, user wallets

## Crates

| Crate | Purpose |
|-------|---------|
| `whyhub-core` | Blocks, transactions, crypto, chain validation |
| `whyhub-api` | Axum REST server |

## Run locally

```bash
# Install Rust: https://rustup.rs
cd apps/blockchain
export WHYHUB_CHAIN_SIGNING_SEED_HEX=<64-char-hex-seed>   # optional; ephemeral key if unset
cargo run -p whyhub-api
```

Default listen address: `http://0.0.0.0:8081` (`WHYHUB_CHAIN_PORT` to override).

## Docker

Included in the full local stack:

```bash
./scripts/docker-up.sh
```

Blockchain health: http://localhost:8081/health

Point the API at the service:

```json
"Blockchain": {
  "Endpoint": "http://localhost:8081",
  "PollIntervalSeconds": 5
}
```

## REST API

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/health` | GET | Liveness |
| `/api/v1/chain/transactions` | POST | Anchor `{ content_hash, metadata }` (idempotent by hash) |
| `/api/v1/chain/transactions/{id}` | GET | Fetch anchored transaction |
| `/api/v1/chain/verify` | POST | Verify `{ content_hash }` |

## Explorer API

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/v1/explorer/blocks` | GET | Paginated blocks (`page`, `page_size`) |
| `/api/v1/explorer/blocks/{hash}` | GET | Block detail with transactions |
| `/api/v1/explorer/transactions/{id}` | GET | Transaction detail |
| `/api/v1/explorer/verify` | POST | Verify `{ content_hash }` |

## Tests

```bash
cd apps/blockchain
cargo test
```

See [docs/adr/002-blockchain-audit-anchoring.md](../../docs/adr/002-blockchain-audit-anchoring.md).
