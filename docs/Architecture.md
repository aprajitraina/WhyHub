# WhyHub Architecture

This document describes the system architecture for WhyHub MVP, including diagrams, boundaries, data flows, and scalability considerations.

## Architectural Style

WhyHub follows **Clean Architecture** with **Domain-Driven Design** and **Vertical Slice Architecture** using **CQRS** (via MediatR).

### Layer Responsibilities

| Layer | Location | Responsibility |
|-------|----------|----------------|
| Domain | `apps/api` (Domain project) | Entities, value objects, domain events, domain services |
| Application | `apps/api` (Application project) | Commands, queries, handlers, validators, DTOs |
| Infrastructure | `apps/api` (Infrastructure project) | EF Core, Redis, MinIO, email, blockchain client |
| Presentation | `apps/api` (Api project) | Controllers, SignalR hubs, middleware, DI |
| Blockchain Core | `apps/blockchain` | Wallets, blocks, transactions, validation, explorer API |
| Web UI | `apps/web` | React SPA |
| Shared Contracts | `packages/contracts` | OpenAPI specs, shared types |

### Key Principles

1. **Dependencies point inward** — Domain has zero external dependencies
2. **Space is the tenancy boundary** — All collaborative data is space-scoped
3. **PostgreSQL is source of truth** — Blockchain stores integrity proofs
4. **Fail secure** — Authorization failures return 403, never partial data
5. **Async audit pipeline** — Domain events → outbox → blockchain anchoring

---

## High-Level Architecture

```mermaid
flowchart TB
    subgraph Clients
        WEB[Web App<br/>React + Vite]
        MOB[Mobile App<br/>React Native - Future]
    end

    subgraph Edge
        RP[Reverse Proxy<br/>TLS Termination]
    end

    subgraph Apps
        API[API Service<br/>ASP.NET Core 10]
        CHAIN[Blockchain Service<br/>Rust - Audit Anchoring]
    end

    subgraph Data
        PG[(PostgreSQL)]
        REDIS[(Redis)]
        MINIO[(MinIO)]
    end

    subgraph FutureServices
        NOTIF[Notification Service]
        SEARCH[Search Service]
        FILE[File Service]
    end

    subgraph Observability
        OTEL[OpenTelemetry Collector]
        PROM[Prometheus]
        GRAF[Grafana]
    end

    WEB -->|HTTPS / WSS| RP
    MOB -.->|HTTPS / WSS| RP
    RP --> API
    API -->|gRPC/REST| CHAIN
    API --> PG
    API --> REDIS
    API --> MINIO
    API -.-> NOTIF
    API -.-> SEARCH
    API -.-> FILE
    API --> OTEL
    CHAIN --> OTEL
    OTEL --> PROM
    PROM --> GRAF
```

### Why this topology

- **Monolithic API for MVP** — Faster delivery; clear module boundaries allow extraction to `services/` later
- **Dedicated blockchain service** — Isolates crypto logic; different runtime (Rust); independently versioned
- **Redis** — Required for SignalR scale-out and distributed rate limiting

### Alternatives considered

| Approach | Pros | Cons | Decision |
|----------|------|------|----------|
| Microservices from day one | Independent deploy | Operational overhead for MVP | Rejected; extract later |
| Blockchain inside API | Simpler deploy | Mixed concerns; weaker portfolio story | Rejected |
| Serverless (Lambda) | Auto-scale | Cold starts; SignalR complexity | Rejected for MVP |

### Scalability

- API: horizontal pod/instance scaling behind load balancer
- Redis: cluster mode for high availability
- PostgreSQL: read replicas; connection pooling
- MinIO: distributed mode or migrate to cloud S3
- Blockchain: single node v1 → multi-node with consensus later

---

## Component Diagram

```mermaid
flowchart LR
    subgraph WebApp["apps/web"]
        PAGES[Feature Pages]
        RQ[React Query]
        SR_CLIENT[SignalR Client]
        PAGES --> RQ
        PAGES --> SR_CLIENT
    end

    subgraph ApiApp["apps/api"]
        CTRL[REST Controllers]
        HUBS[SignalR Hubs]
        MED[MediatR Pipeline]
        DOM[Domain Layer]
        INF[Infrastructure]

        CTRL --> MED
        HUBS --> MED
        MED --> DOM
        MED --> INF
    end

    subgraph ChainApp["apps/blockchain"]
        WALLET[Wallet Module]
        TX[Transaction Module]
        BLOCK[Block Module]
        VALID[Validation Engine]
        EXPLORER[Explorer API]

        TX --> BLOCK
        BLOCK --> VALID
        WALLET --> TX
        EXPLORER --> BLOCK
    end

    subgraph Packages
        CONTRACTS[packages/contracts]
        UI[packages/ui]
        SHARED[packages/shared]
    end

    RQ -->|REST| CTRL
    SR_CLIENT -->|WSS| HUBS
    INF -->|gRPC| TX
    INF --> PG[(PostgreSQL)]
    INF --> REDIS[(Redis)]
    INF --> MINIO[(MinIO)]
    WebApp --> CONTRACTS
    WebApp --> UI
    ApiApp --> CONTRACTS
```

### Component notes

| Component | Responsibility |
|-----------|----------------|
| MediatR Pipeline | Validation, logging, authorization, transaction behaviors |
| Infrastructure | Implements repository interfaces; external service clients |
| Wallet Module | Key pair generation; never persists private keys in API DB |
| Block Module | Groups audit transactions; maintains hash chain |
| Explorer API | Read-only access to chain for verification UI |

---

## Request Flow (Authenticated API Call)

```mermaid
sequenceDiagram
    participant Client as Web Client
    participant Proxy as Reverse Proxy
    participant API as API Controller
    participant Auth as Auth Middleware
    participant MediatR as MediatR Handler
    participant AuthZ as Authorization Service
    participant Repo as Repository
    participant DB as PostgreSQL

    Client->>Proxy: GET /api/v1/spaces/{id}
    Proxy->>API: Forward request + JWT
    API->>Auth: Validate JWT
    Auth-->>API: ClaimsPrincipal
    API->>MediatR: Send Query
    MediatR->>AuthZ: Check Space membership + role
    AuthZ-->>MediatR: Authorized
    MediatR->>Repo: Load Space
    Repo->>DB: SELECT with SpaceId filter
    DB-->>Repo: Row(s)
    Repo-->>MediatR: Domain entity
    MediatR-->>API: Response DTO
    API-->>Client: 200 OK + JSON
```

### Request flow guarantees

1. JWT validated before handler execution
2. Space-scoped queries always filter by `SpaceId` and membership
3. Global exception handler returns RFC 7807 Problem Details
4. Correlation ID propagated through logs and traces

---

## Authentication Flow

```mermaid
sequenceDiagram
    participant User as User
    participant Web as Web App
    participant API as Auth Controller
    participant Handler as LoginCommandHandler
    participant DB as PostgreSQL
    participant Redis as Redis

    User->>Web: Enter email + password
    Web->>API: POST /api/v1/auth/login
    API->>Handler: LoginCommand
    Handler->>DB: Find user by email
    DB-->>Handler: User record
    Handler->>Handler: Verify password (Argon2id)
    alt Invalid credentials
        Handler-->>API: Unauthorized
        API-->>Web: 401 Problem Details
    else Valid credentials
        Handler->>Handler: Generate access JWT (15 min)
        Handler->>Handler: Generate refresh token
        Handler->>DB: Store refresh token hash
        Handler->>Redis: Optional session metadata
        Handler-->>API: TokenResponse
        API-->>Web: 200 { accessToken, refreshToken }
        Web->>Web: Store tokens (httpOnly cookie or secure storage)
    end

    Note over Web,API: Subsequent requests include Authorization: Bearer {accessToken}

    Web->>API: POST /api/v1/auth/refresh
    API->>Handler: RefreshTokenCommand
    Handler->>DB: Validate refresh token hash
    Handler->>Handler: Rotate refresh token
    Handler-->>API: New TokenResponse
    API-->>Web: 200 { new tokens }
```

### Token strategy

| Token | Lifetime | Storage |
|-------|----------|---------|
| Access (JWT) | 15 minutes | Memory / short-lived storage |
| Refresh | 7 days (rotating) | HttpOnly secure cookie preferred |

### Future considerations

- MFA step-up after password validation
- Device binding via refresh token metadata
- OAuth2/OIDC providers (Google, GitHub)

---

## User Login Sequence (End-to-End)

```mermaid
sequenceDiagram
    participant U as User
    participant W as Web Login Page
    participant RQ as React Query
    participant API as API Gateway
    participant VAL as FluentValidation
    participant H as LoginHandler
    participant DB as PostgreSQL
    participant R as Redis Rate Limiter

    U->>W: Submit login form
    W->>RQ: mutate(login)
    RQ->>API: POST /api/v1/auth/login
    API->>R: Check rate limit
    alt Rate limited
        R-->>API: 429 Too Many Requests
        API-->>W: Problem Details
    end
    API->>VAL: Validate LoginCommand
    alt Validation failed
        VAL-->>API: 400 Problem Details
        API-->>W: Show field errors
    end
    API->>H: Dispatch command
    H->>DB: Get user + password hash
    H->>H: Verify Argon2id hash
    alt Email not verified
        H-->>API: 403 EmailNotVerified
    else Account locked
        H-->>API: 423 Locked
    else Success
        H->>DB: Persist refresh token
        H-->>API: AuthTokensDto
        API-->>RQ: 200 OK
        RQ-->>W: Update auth context
        W-->>U: Redirect to dashboard
    end
```

---

## Audit Anchoring Flow

```mermaid
sequenceDiagram
    participant API as API Handler
    participant DB as PostgreSQL
    participant Outbox as Outbox Table
    participant Worker as Background Worker
    participant Chain as Blockchain Service
    participant Block as Block Store

    API->>DB: Commit business transaction + AuditEvent
    API->>Outbox: Insert AuditAnchoringMessage
    Worker->>Outbox: Poll pending messages
    Worker->>Chain: SubmitAuditTransaction(hash, metadata)
    Chain->>Chain: Sign transaction
    Chain->>Block: Append to pending block
    Chain-->>Worker: TxId + BlockHash
    Worker->>DB: Update AuditEvent.ChainReference
    Worker->>Outbox: Mark processed
```

### Why outbox pattern

- API response not blocked on blockchain latency
- At-least-once delivery with idempotent chain writes
- Retry on blockchain service failure

---

## Deployment Diagram (MVP — Docker Compose)

```mermaid
flowchart TB
    subgraph Host["Developer Machine / Single VM"]
        subgraph Compose["Docker Compose"]
            NGINX[nginx<br/>:443]
            API_C[api container<br/>:8080]
            WEB_C[web container<br/>:5173]
            CHAIN_C[blockchain container<br/>:50051]
            PG_C[postgres<br/>:5432]
            REDIS_C[redis<br/>:6379]
            MINIO_C[minio<br/>:9000]
        end
    end

    USER[User Browser] -->|HTTPS| NGINX
    NGINX --> WEB_C
    NGINX -->|/api| API_C
    NGINX -->|/hubs| API_C
    API_C --> PG_C
    API_C --> REDIS_C
    API_C --> MINIO_C
    API_C --> CHAIN_C
```

### Production deployment (future — Milestone 18)

```mermaid
flowchart TB
    subgraph Cloud
        LB[Cloud Load Balancer]
        subgraph K8s["Kubernetes Cluster"]
            API_POD[API Pods x N]
            WEB_POD[Web Pods]
            CHAIN_POD[Blockchain Pod]
            REDIS_POD[Redis]
        end
        RDS[(Managed PostgreSQL)]
        S3[(S3 / MinIO)]
    end

    USERS[Users] --> LB
    LB --> WEB_POD
    LB --> API_POD
    API_POD --> RDS
    API_POD --> REDIS_POD
    API_POD --> S3
    API_POD --> CHAIN_POD
```

---

## Bounded Contexts

| Context | Aggregates | Integration |
|---------|------------|-------------|
| Identity | User, RefreshToken, Device | Email provider |
| Workspace | Space, SpaceMember, Invitation | Identity |
| Collaboration | Message, Note, Task, FileItem | Workspace, Files |
| Audit | AuditEvent | Blockchain |
| Chain | Wallet, Transaction, Block | Audit (via API) |

Contexts communicate via:

- **Synchronous** — Application service calls within monolith
- **Async** — Outbox messages for audit anchoring
- **Future** — Event bus between extracted microservices

---

## RBAC Authorization Model

Four fixed roles for MVP: **Owner**, **Admin**, **Member**, **Guest**.

```mermaid
flowchart LR
    REQ[Incoming Request] --> AUTH[JWT Authentication]
    AUTH --> CTX[Resolve User + Space Context]
    CTX --> POL[Permission Policy Engine]
    POL --> ROLE[Load Member Role]
    ROLE --> CHECK{Permission granted?}
    CHECK -->|Yes| HANDLER[Execute Handler]
    CHECK -->|No| DENY[403 Forbidden]
```

### Extensibility (future custom roles)

- `Permission` enum/table (e.g., `space:members:invite`)
- `RolePermission` mapping table
- MVP roles map to static permission sets in code
- Migration path: seed default roles → allow custom `SpaceRole` entities

See ADR-005 in `docs/adr/`.

---

## Cross-Cutting Concerns

| Concern | Implementation |
|---------|----------------|
| Validation | FluentValidation + MediatR pipeline behavior |
| Logging | Serilog with enrichers (UserId, SpaceId, CorrelationId) |
| Tracing | OpenTelemetry ASP.NET instrumentation |
| Caching | `IDistributedCache` (Redis) |
| Rate limiting | ASP.NET rate limiter + Redis for distributed |
| Exception handling | `IExceptionHandler` → Problem Details |
| API versioning | URL segment `api/v1` |

---

## Failure Modes

| Failure | Behavior |
|---------|----------|
| PostgreSQL down | 503; readiness probe fails |
| Redis down | SignalR degraded; rate limit falls back to in-memory per instance |
| MinIO down | File upload/download fails; other features work |
| Blockchain down | Writes succeed; audit anchoring queued in outbox |
| Invalid JWT | 401 Unauthorized |

---

## Related Documents

- [TechStack.md](TechStack.md)
- [Security.md](Security.md)
- [database/DatabaseDesign.md](database/DatabaseDesign.md)
- [APIStandards.md](APIStandards.md)
- [adr/](adr/)
