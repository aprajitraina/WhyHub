# WhyHub API — ASP.NET Core 10

Modular monolith backend using Clean Architecture, CQRS (MediatR), and vertical slices.

## Solution Structure

```
apps/api/
├── WhyHub.sln
├── Directory.Build.props      # Shared analyzers and build settings
├── src/
│   ├── WhyHub.SharedKernel/ # Result, Entity, Guard primitives
│   ├── WhyHub.Domain/       # Domain entities and rules (modules)
│   ├── WhyHub.Application/  # CQRS handlers, validators, behaviors
│   ├── WhyHub.Infrastructure/ # EF Core, Redis, MinIO, external clients
│   └── WhyHub.Api/          # Controllers, middleware, DI bootstrap
└── tests/
    ├── WhyHub.Domain.UnitTests/
    ├── WhyHub.Application.UnitTests/
    ├── WhyHub.Api.IntegrationTests/
    └── WhyHub.ArchitectureTests/
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (see `global.json`)
- Docker (optional, for dependencies)

## Run Locally

```bash
# Start dependencies
docker compose -f infra/docker/docker-compose.yml up -d postgres redis minio

# Run API
cd apps/api
dotnet run --project src/WhyHub.Api/WhyHub.Api.csproj
```

- Swagger: http://localhost:5080/swagger
- Health: http://localhost:5080/health
- Status: http://localhost:5080/api/v1/status

## Run Tests

```bash
cd apps/api
dotnet test WhyHub.slnx
```

Docker-backed PostgreSQL tests are marked `[DockerFact]` and skip when Docker is unavailable.

## Database Migrations

```bash
# Apply migrations (PowerShell)
../../scripts/db-migrate.ps1

# Create a new migration
dotnet ef migrations add <Name> \
  --project src/WhyHub.Infrastructure/WhyHub.Infrastructure.csproj \
  --startup-project src/WhyHub.Api/WhyHub.Api.csproj \
  --output-dir Persistence/Migrations
```

## Docker (full stack)

```bash
# From repo root — builds api, web, blockchain + infra
./scripts/docker-up.sh

# Dependencies only (run API/web on host)
docker compose -f infra/docker/docker-compose.yml up -d postgres redis minio blockchain
```

| Mode | Web | API |
|------|-----|-----|
| Docker full stack | http://localhost:3000 | http://localhost:8080 |
| Native dev | http://localhost:5173 | http://localhost:5080 |

See `infra/docker/.env.example` for configuration variables.

## Cross-Cutting (configured from day one)

| Concern | Implementation |
|---------|----------------|
| API versioning | Asp.Versioning (`/api/v1/`) |
| Rate limiting | Fixed window per IP |
| Health checks | `/health`, `/health/ready` |
| Logging | Serilog structured logging |
| Tracing | OpenTelemetry (console exporter) |
| Errors | RFC 7807 Problem Details |
| Analyzers | Microsoft.CodeAnalysis.NetAnalyzers |

## Module Layout (Vertical Slices)

Features are organized by bounded context inside `Application/`:

```
Application/
├── Auth/
├── Spaces/
├── Chat/
└── Health/          # example slice (Milestone 2)
```

Each module can be extracted to `services/` later without restructuring handlers.

## Authentication (Milestone 4)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/auth/register` | POST | Anonymous |
| `/api/v1/auth/login` | POST | Anonymous |
| `/api/v1/auth/refresh` | POST | Anonymous |
| `/api/v1/auth/logout` | POST | Bearer |
| `/api/v1/auth/verify-email` | POST | Anonymous |
| `/api/v1/auth/resend-verification` | POST | Anonymous |
| `/api/v1/auth/forgot-password` | POST | Anonymous |
| `/api/v1/auth/reset-password` | POST | Anonymous |

- Access tokens: JWT (15 min), refresh tokens: opaque (7 days) with rotation
- Passwords: bcrypt (work factor 12) + application pepper
- Email links logged in Development via `LoggingEmailSender`
- Swagger: use **Authorize** with `Bearer {accessToken}`

Web client: `apps/web` (Vite dev server on port 5173, proxies `/api` to the API).

## User Management (Milestone 5)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/users/me` | GET | Bearer |
| `/api/v1/users/me/profile` | PUT | Bearer |
| `/api/v1/users/me/settings` | PUT | Bearer |
| `/api/v1/users/me/avatar` | POST | Bearer (multipart) |
| `/api/v1/users/me/avatar` | DELETE | Bearer |
| `/api/v1/users/me/sessions` | GET | Bearer |
| `/api/v1/users/me/sessions/{sessionId}` | DELETE | Bearer |
| `/api/v1/users/me/sessions/revoke-others` | POST | Bearer |
| `/api/v1/users/me/activity` | GET | Bearer |

- Avatars stored in MinIO (`Storage` config); falls back to in-memory storage when `Storage:Endpoint` is empty (tests)
- Sessions map to active refresh tokens; JWT includes `sid` claim for current session detection
- Activity events recorded for profile, settings, avatar, and session actions

## Space Management (Milestone 6)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}` | GET, PATCH, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/members` | GET | Bearer |
| `/api/v1/spaces/{spaceId}/members/{userId}` | PATCH, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/invitations` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}/transfer-ownership` | POST | Bearer |
| `/api/v1/invitations/accept` | POST | Bearer |
| `/api/v1/invitations/decline` | POST | Bearer |

- RBAC via `SpacePermission` checks (Owner, Admin, Member, Guest)
- Invitations emailed with opaque tokens; accept requires matching authenticated email

## Chat (Milestone 7)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces/{spaceId}/messages` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}/messages/{messageId}` | PATCH, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/messages/{messageId}/read` | POST | Bearer |
| `/hubs/v1/chat` | WebSocket (SignalR) | Bearer (`access_token` query or header) |

- Real-time events: `ReceiveMessage`, `UserTyping`, `MessageRead`, `UserJoined`, `UserLeft`
- Hub groups: `space:{spaceId}`; Redis backplane when `ConnectionStrings:Redis` is configured
- Guests can read messages but cannot send (`ContentCreate` required)
- Optional `attachmentFileId` on send (file storage in Milestone 8)

## Files (Milestone 8)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces/{spaceId}/folders` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}/folders/{folderId}` | DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/files` | GET, POST (multipart) | Bearer |
| `/api/v1/spaces/{spaceId}/files/{fileId}` | GET, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/files/{fileId}/download` | GET | Bearer |
| `/api/v1/spaces/{spaceId}/files/{fileId}/versions` | GET, POST (multipart) | Bearer |

- Blobs stored in MinIO; metadata in PostgreSQL (`folders`, `file_items`, `file_versions`)
- AES-256-GCM envelope encryption per space (DEK derived from `FileEncryption:MasterKey`)
- Max upload size 100 MB (`Files:MaxFileSizeBytes`)
- Guests can download but cannot upload (`ContentCreate` required)

## Notes (Milestone 9)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces/{spaceId}/notes` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}/notes/{noteId}` | GET, PATCH, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/notes/{noteId}/versions` | GET | Bearer |

- Markdown content with version history on content changes
- PATCH supports debounced autosave from the web editor
- Guests can read notes but cannot create (`ContentCreate` required)

## Tasks (Milestone 10)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces/{spaceId}/tasks` | GET, POST | Bearer |
| `/api/v1/spaces/{spaceId}/tasks/{taskId}` | PATCH, DELETE | Bearer |
| `/api/v1/spaces/{spaceId}/tasks/{taskId}/move` | POST | Bearer |

- Kanban statuses: `Todo`, `InProgress`, `Done`
- Priorities: `None`, `Low`, `Medium`, `High`
- Assignee must be a space member; drag-and-drop uses `/move` with `sortOrder`
- Guests can view the board but cannot create tasks

## Audit Anchoring (Milestone 11)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/spaces/{spaceId}/audit-events` | GET | Bearer (`AuditRead`) |

**Pipeline**

1. Critical handlers record `audit_events` + `outbox_messages` in the same DB transaction as business writes
2. `OutboxPublisherHostedService` polls the outbox and calls the blockchain service
3. On success, `audit_events.chain_tx_id` / `chain_block_hash` are updated and a row is cached in `chain_transactions`

**Anchored actions (v1):** `file.uploaded`, `space.member.invited`, `space.member.joined`, `space.member.removed`

**Blockchain client**

- `Blockchain:Endpoint` set → `HttpBlockchainClient` calls Rust service at `POST /api/v1/chain/transactions`
- Empty endpoint (tests/local default) → `InMemoryBlockchainClient`

**Rust service** (`apps/blockchain`): `cargo run -p whyhub-api` (port `8081` by default). Set `WHYHUB_CHAIN_SIGNING_SEED_HEX` for a stable Ed25519 service key.

## Explorer (Milestone 12)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/explorer/blocks` | GET | Bearer |
| `/api/v1/explorer/blocks/{hash}` | GET | Bearer |
| `/api/v1/explorer/transactions/{transactionId}` | GET | Bearer |
| `/api/v1/explorer/verify` | POST | Bearer |
| `/api/v1/spaces/{spaceId}/audit-events/{auditEventId}/verify` | POST | Bearer (`AuditRead`) |

- Proxies read/verify calls to the blockchain service (`IBlockchainClient`)
- Rust service also exposes `/api/v1/explorer/*` directly when run standalone
- Web UI: `/explorer`, `/explorer/blocks/:hash`, `/explorer/transactions/:id`, `/spaces/:spaceId/audit`

## Notifications (Milestone 13)

| Endpoint | Method | Auth |
|----------|--------|------|
| `/api/v1/notifications` | GET | Bearer |
| `/api/v1/notifications/unread-count` | GET | Bearer |
| `/api/v1/notifications/{notificationId}/read` | POST | Bearer |
| `/api/v1/notifications/read-all` | POST | Bearer |

**Event types:** `space.invitation`, `chat.mention`, `task.assigned`

- In-app notifications stored in `notifications` table; bell UI polls unread count
- Email: `LoggingEmailSender` by default; set `Email:Smtp:Host` for SMTP delivery
- Mentions parsed from chat messages (`@displayName` or email local-part)

