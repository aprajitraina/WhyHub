# WhyHub Requirements

This document defines functional and non-functional requirements for the WhyHub MVP and notes future capabilities.

## Document Conventions

| Priority | Meaning |
|----------|---------|
| **P0** | Must have for MVP launch |
| **P1** | Should have for MVP; can slip one milestone |
| **P2** | Post-MVP |

| Status | Meaning |
|--------|---------|
| Planned | Scoped for upcoming milestone |
| Future | Explicitly deferred |

---

## Functional Requirements

### FR-AUTH: Authentication

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-AUTH-01 | Users can register with email and password | P0 | Planned (M4) |
| FR-AUTH-02 | Users can log in and receive JWT access token | P0 | Planned (M4) |
| FR-AUTH-03 | Users can refresh access tokens via refresh token rotation | P0 | Planned (M4) |
| FR-AUTH-04 | Users can request password reset via email | P0 | Planned (M4) |
| FR-AUTH-05 | Users must verify email before full account access | P0 | Planned (M4) |
| FR-AUTH-06 | Users can log out (invalidate refresh token) | P0 | Planned (M4) |
| FR-AUTH-07 | MFA via TOTP | P2 | Future |

### FR-USER: User Management

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-USER-01 | Users can view and edit profile (display name, bio) | P0 | Planned (M5) |
| FR-USER-02 | Users can upload and change avatar | P1 | Planned (M5) |
| FR-USER-03 | Users can update account settings (timezone, locale) | P1 | Planned (M5) |
| FR-USER-04 | Users can view their activity feed | P1 | Planned (M5) |
| FR-USER-05 | Users can view and revoke active sessions/devices | P1 | Planned (M5) |

### FR-SPACE: Spaces

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-SPACE-01 | Users can create a private Space | P0 | Planned (M6) |
| FR-SPACE-02 | Space Owner can rename a Space | P0 | Planned (M6) |
| FR-SPACE-03 | Space Owner can delete a Space | P0 | Planned (M6) |
| FR-SPACE-04 | Space Owner/Admin can invite users by email | P0 | Planned (M6) |
| FR-SPACE-05 | Invited users can accept or decline invitations | P0 | Planned (M6) |
| FR-SPACE-06 | Space Owner/Admin can remove members | P0 | Planned (M6) |
| FR-SPACE-07 | Space Owner can assign roles (Owner, Admin, Member, Guest) | P0 | Planned (M6) |
| FR-SPACE-08 | Space Owner can transfer ownership | P1 | Planned (M6) |
| FR-SPACE-09 | Custom roles and granular permissions | P2 | Future |

### FR-CHAT: Real-Time Messaging

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-CHAT-01 | Members can send and receive messages in real time | P0 | Planned (M7) |
| FR-CHAT-02 | Typing indicators | P1 | Planned (M7) |
| FR-CHAT-03 | Read receipts | P1 | Planned (M7) |
| FR-CHAT-04 | Message attachments (files) | P1 | Planned (M7) |
| FR-CHAT-05 | Message edit and delete (with audit) | P1 | Planned (M7) |

### FR-NOTE: Notes

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-NOTE-01 | Members can create notes with Markdown content | P0 | Planned (M9) |
| FR-NOTE-02 | Notes autosave while editing | P0 | Planned (M9) |
| FR-NOTE-03 | Notes maintain version history | P1 | Planned (M9) |
| FR-NOTE-04 | Rich text editing beyond Markdown | P2 | Future |

### FR-TASK: Tasks

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-TASK-01 | Members can create tasks on a Kanban board | P0 | Planned (M10) |
| FR-TASK-02 | Tasks support status columns (e.g., Todo, In Progress, Done) | P0 | Planned (M10) |
| FR-TASK-03 | Tasks support due dates and priority | P1 | Planned (M10) |
| FR-TASK-04 | Tasks can be assigned to Space members | P1 | Planned (M10) |
| FR-TASK-05 | Task change notifications | P1 | Planned (M13) |

### FR-FILE: Files

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-FILE-01 | Members can upload files to a Space | P0 | Planned (M8) |
| FR-FILE-02 | Members can download files they have access to | P0 | Planned (M8) |
| FR-FILE-03 | Members can organize files in folders | P1 | Planned (M8) |
| FR-FILE-04 | Files support versioning | P1 | Planned (M8) |
| FR-FILE-05 | Files are encrypted at rest (server-side envelope encryption MVP) | P0 | Planned (M8) |
| FR-FILE-06 | File preview for common formats | P2 | Future |
| FR-FILE-07 | Client-side E2E encryption for files | P2 | Future |

### FR-BLOCKCHAIN: Audit Anchoring

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-CHAIN-01 | System generates user wallets (key pairs) | P0 | Planned (M11) |
| FR-CHAIN-02 | Critical actions produce signed audit transactions | P0 | Planned (M11) |
| FR-CHAIN-03 | Audit transactions are grouped into blocks | P0 | Planned (M11) |
| FR-CHAIN-04 | Blocks are validated (hash chain integrity) | P0 | Planned (M11) |
| FR-CHAIN-05 | Explorer API exposes blocks, transactions, and verification | P0 | Planned (M12) |
| FR-CHAIN-06 | P2P networking between nodes | P2 | Future |
| FR-CHAIN-07 | Consensus mechanism | P2 | Future |
| FR-CHAIN-08 | Smart contracts | P2 | Future |

### FR-AUDIT: Audit History

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-AUDIT-01 | Space Owners/Admins can view audit log for their Space | P0 | Planned (M11) |
| FR-AUDIT-02 | Audit entries include actor, action, timestamp, and content hash | P0 | Planned (M11) |
| FR-AUDIT-03 | Users can verify audit entry against blockchain record | P0 | Planned (M12) |

### FR-ADMIN: Administration

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-ADMIN-01 | System admin can view registered users | P2 | Future |
| FR-ADMIN-02 | System admin dashboard with analytics | P2 | Future |
| FR-ADMIN-03 | System health and performance metrics | P1 | Planned (M17) |

### FR-NOTIFY: Notifications

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| FR-NOTIFY-01 | In-app notifications for invites and mentions | P1 | Planned (M13) |
| FR-NOTIFY-02 | Email notifications for critical events | P1 | Planned (M13) |

---

## Non-Functional Requirements

### NFR-PERF: Performance

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-PERF-01 | API CRUD p95 latency | &lt; 200ms (excl. file upload) |
| NFR-PERF-02 | SignalR message delivery | &lt; 500ms p95 in local/staging |
| NFR-PERF-03 | File upload | Support files up to 100 MB (MVP) |
| NFR-PERF-04 | Concurrent users per Space (MVP) | 50 simultaneous chat users |

### NFR-SCALE: Scalability

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-SCALE-01 | Horizontal API scaling | Stateless API behind load balancer |
| NFR-SCALE-02 | SignalR scale-out | Redis backplane from Milestone 7 |
| NFR-SCALE-03 | Database | Connection pooling; read replicas post-MVP |
| NFR-SCALE-04 | Object storage | MinIO S3-compatible; migratable to AWS S3 |

### NFR-SEC: Security

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-SEC-01 | Transport encryption | HTTPS/TLS everywhere |
| NFR-SEC-02 | Password storage | Argon2id or bcrypt with work factor ≥ 12 |
| NFR-SEC-03 | Token security | Short-lived JWT (15 min); refresh rotation |
| NFR-SEC-04 | Authorization | RBAC enforced on every protected endpoint |
| NFR-SEC-05 | Rate limiting | Per-IP and per-user limits on auth endpoints |
| NFR-SEC-06 | Input validation | FluentValidation on all commands |
| NFR-SEC-07 | Secrets management | Environment variables / secret store; never in git |
| NFR-SEC-08 | Audit immutability | Audit records hash-anchored; append-only chain |

See [Security.md](Security.md) for full security model.

### NFR-REL: Reliability

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-REL-01 | API availability (production) | 99.9% monthly |
| NFR-REL-02 | Data durability | PostgreSQL backups; MinIO replication post-MVP |
| NFR-REL-03 | Graceful degradation | Blockchain service failure does not block reads; writes queue |

### NFR-OBS: Observability

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-OBS-01 | Structured logging | Serilog with correlation IDs |
| NFR-OBS-02 | Distributed tracing | OpenTelemetry from Milestone 3 |
| NFR-OBS-03 | Metrics | Prometheus-compatible endpoints (M17) |
| NFR-OBS-04 | Health checks | Liveness and readiness for all services |

### NFR-MAINT: Maintainability

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-MAINT-01 | Architecture | Clean Architecture with vertical slices |
| NFR-MAINT-02 | Test coverage | ≥ 80% on Application layer critical paths |
| NFR-MAINT-03 | API documentation | OpenAPI/Swagger for all REST endpoints |
| NFR-MAINT-04 | ADRs | All significant decisions documented |

### NFR-COMPAT: Compatibility

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-COMPAT-01 | Browsers | Last 2 versions of Chrome, Firefox, Safari, Edge |
| NFR-COMPAT-02 | API versioning | URL-based `/api/v1/` |
| NFR-COMPAT-03 | Mobile | React Native app post-MVP; API-first design |

### NFR-DEVEX: Developer Experience

| ID | Requirement | Target |
|----|-------------|--------|
| NFR-DEVEX-01 | Local setup | Single `docker compose up` for dependencies |
| NFR-DEVEX-02 | CI feedback | PR checks complete in &lt; 10 minutes |
| NFR-DEVEX-03 | Migrations | EF Core migrations with rollback support |

---

## Assumptions

1. MVP targets single-region deployment
2. Email delivery uses a transactional provider (e.g., SendGrid, SES)
3. Blockchain v1 runs as a single trusted node (audit anchoring, not public chain)
4. English-only UI for MVP

## Constraints

1. No application code in Milestone 1
2. Four fixed RBAC roles for MVP
3. No P2P or consensus in blockchain v1
4. Portfolio timeline favors depth over feature breadth

## Related Documents

- [Vision.md](Vision.md)
- [Architecture.md](Architecture.md)
- [DatabaseDesign.md](database/DatabaseDesign.md)
- [APIStandards.md](APIStandards.md)
- [Roadmap.md](Roadmap.md)
