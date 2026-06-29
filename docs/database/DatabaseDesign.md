# WhyHub Database Design

This document describes the initial relational data model for WhyHub MVP. PostgreSQL is the system of record.

---

## Design Principles

1. **Space-scoped tenancy** — Collaborative entities include `space_id` FK
2. **UUID primary keys** — Avoid sequential ID enumeration
3. **Soft delete where needed** — `deleted_at` for recoverable entities
4. **Audit separation** — `audit_events` append-only; chain reference updated async
5. **Normalized RBAC** — Membership table carries role; permissions in code (MVP)

---

## Entity Relationship Diagram

```mermaid
erDiagram
    users ||--o{ refresh_tokens : has
    users ||--o{ space_members : participates
    users ||--o{ spaces : owns
    users ||--o| wallets : has
    users ||--o{ devices : uses

    spaces ||--o{ space_members : contains
    spaces ||--o{ space_invitations : has
    spaces ||--o{ messages : contains
    spaces ||--o{ notes : contains
    spaces ||--o{ tasks : contains
    spaces ||--o{ file_items : contains
    spaces ||--o{ audit_events : logs
    spaces ||--o{ folders : organizes

    notes ||--o{ note_versions : versions
    file_items ||--o{ file_versions : versions
    folders ||--o{ file_items : contains
    tasks }o--o| users : assigned_to

    messages }o--o| file_items : attachment
    audit_events }o--o| chain_transactions : anchored_by

    users {
        uuid id PK
        varchar email UK
        varchar password_hash
        varchar display_name
        text bio
        varchar avatar_object_key
        boolean email_verified
        timestamptz created_at
        timestamptz updated_at
        timestamptz deleted_at
    }

    refresh_tokens {
        uuid id PK
        uuid user_id FK
        varchar token_hash UK
        varchar device_info
        timestamptz expires_at
        timestamptz revoked_at
        timestamptz created_at
    }

    spaces {
        uuid id PK
        uuid owner_id FK
        varchar name
        text description
        varchar slug UK
        jsonb settings
        timestamptz created_at
        timestamptz updated_at
        timestamptz deleted_at
    }

    space_members {
        uuid id PK
        uuid space_id FK
        uuid user_id FK
        varchar role
        timestamptz joined_at
        timestamptz updated_at
    }

    space_invitations {
        uuid id PK
        uuid space_id FK
        uuid invited_by FK
        varchar email
        varchar role
        varchar token_hash
        varchar status
        timestamptz expires_at
        timestamptz created_at
    }

    messages {
        uuid id PK
        uuid space_id FK
        uuid sender_id FK
        text content
        uuid attachment_file_id FK
        timestamptz edited_at
        timestamptz deleted_at
        timestamptz created_at
    }

    notes {
        uuid id PK
        uuid space_id FK
        uuid author_id FK
        varchar title
        text content_markdown
        int current_version
        timestamptz created_at
        timestamptz updated_at
        timestamptz deleted_at
    }

    note_versions {
        uuid id PK
        uuid note_id FK
        int version_number
        text content_markdown
        uuid edited_by FK
        timestamptz created_at
    }

    tasks {
        uuid id PK
        uuid space_id FK
        varchar title
        text description
        varchar status
        varchar priority
        uuid assignee_id FK
        uuid created_by FK
        date due_date
        int sort_order
        timestamptz created_at
        timestamptz updated_at
        timestamptz deleted_at
    }

    folders {
        uuid id PK
        uuid space_id FK
        uuid parent_folder_id FK
        varchar name
        timestamptz created_at
        timestamptz deleted_at
    }

    file_items {
        uuid id PK
        uuid space_id FK
        uuid folder_id FK
        uuid uploaded_by FK
        varchar name
        varchar content_type
        bigint size_bytes
        varchar storage_key
        varchar encryption_key_id
        varchar content_hash
        int current_version
        timestamptz created_at
        timestamptz deleted_at
    }

    file_versions {
        uuid id PK
        uuid file_item_id FK
        int version_number
        varchar storage_key
        varchar content_hash
        bigint size_bytes
        uuid uploaded_by FK
        timestamptz created_at
    }

    audit_events {
        uuid id PK
        uuid space_id FK
        uuid actor_id FK
        varchar action
        varchar resource_type
        uuid resource_id
        varchar content_hash
        varchar chain_tx_id
        varchar chain_block_hash
        jsonb metadata
        timestamptz occurred_at
    }

    wallets {
        uuid id PK
        uuid user_id FK UK
        varchar public_key
        varchar address
        timestamptz created_at
    }

    devices {
        uuid id PK
        uuid user_id FK
        varchar device_name
        varchar user_agent
        varchar last_ip
        timestamptz last_active_at
        timestamptz created_at
    }

    outbox_messages {
        uuid id PK
        varchar type
        jsonb payload
        timestamptz created_at
        timestamptz processed_at
        int retry_count
    }

    chain_transactions {
        uuid id PK
        varchar chain_tx_id UK
        varchar block_hash
        varchar content_hash
        varchar signature
        timestamptz anchored_at
    }
```

> `chain_transactions` is a local cache/index of blockchain records. Authoritative chain data lives in the Rust blockchain service; this table enables fast joins with `audit_events`.

---

## Table Summaries

### Identity

| Table | Purpose |
|-------|---------|
| `users` | Core user accounts |
| `refresh_tokens` | Hashed refresh token storage |
| `devices` | Session/device tracking |
| `wallets` | Public blockchain wallet metadata (no private keys) |

### Workspace

| Table | Purpose |
|-------|---------|
| `spaces` | Private workspaces |
| `space_members` | User ↔ Space with role |
| `space_invitations` | Pending email invitations |

### Collaboration

| Table | Purpose |
|-------|---------|
| `messages` | Chat messages |
| `notes` / `note_versions` | Notes with version history |
| `tasks` | Kanban tasks |
| `folders` / `file_items` / `file_versions` | File hierarchy and versioning |

### Audit & Integration

| Table | Purpose |
|-------|---------|
| `audit_events` | Append-only application audit log |
| `outbox_messages` | Reliable async delivery to blockchain |
| `chain_transactions` | Local index of anchored transactions |

---

## Indexing Strategy

| Table | Index | Reason |
|-------|-------|--------|
| `users` | `UNIQUE (email) WHERE deleted_at IS NULL` | Login lookup |
| `space_members` | `UNIQUE (space_id, user_id)` | Membership check |
| `space_members` | `(user_id)` | List user's spaces |
| `messages` | `(space_id, created_at DESC)` | Chat pagination |
| `tasks` | `(space_id, status, sort_order)` | Kanban board |
| `file_items` | `(space_id, folder_id)` | Folder listing |
| `audit_events` | `(space_id, occurred_at DESC)` | Audit log viewer |
| `outbox_messages` | `(processed_at) WHERE processed_at IS NULL` | Worker polling |
| `refresh_tokens` | `(user_id)` | Session revocation |

---

## Multi-Tenancy Enforcement

Every space-scoped query **must** include:

```sql
WHERE space_id = @spaceId
  AND EXISTS (
    SELECT 1 FROM space_members sm
    WHERE sm.space_id = @spaceId
      AND sm.user_id = @currentUserId
  )
```

Implement via:

- EF Core global query filters (careful with admin queries)
- Repository methods that require `SpaceId` parameter
- Integration tests verifying cross-space access fails

---

## Migrations

- EF Core Code-First migrations in `apps/api`
- Naming: `YYYYMMDDHHMMSS_Description`
- Always provide `Down` migration where safe
- Seed data: default system permissions (future), no prod secrets

---

## Data Retention

| Data | Retention (MVP) |
|------|-----------------|
| Soft-deleted entities | 30 days then hard delete (configurable) |
| Audit events | Indefinite |
| Refresh tokens | Until expiry or revocation |
| Outbox processed messages | 7 days then archive |

---

## Scalability Considerations

| Concern | Strategy |
|---------|----------|
| Large chat history | Partition `messages` by `space_id` or time (post-MVP) |
| Audit volume | Partition `audit_events` monthly; archive cold data |
| File metadata | `file_items` stays lean; blobs in MinIO |
| Read load | Read replicas for reporting and explorer joins |
| Full-text search | Extract to `services/search` with Elasticsearch (future) |

---

## Alternatives Considered

| Decision | Alternative | Why rejected |
|----------|-------------|--------------|
| PostgreSQL only | MongoDB for messages | RBAC joins and transactions matter more |
| Event sourcing for all entities | Full event store | Over-engineering for MVP |
| Blockchain as primary DB | Chain stores all data | Query performance and mutability requirements |

---

## Related Documents

- [Architecture.md](Architecture.md)
- [Security.md](Security.md)
- [Requirements.md](Requirements.md)
