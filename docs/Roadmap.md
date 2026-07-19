# WhyHub Roadmap

Development roadmap organized by milestones. Each milestone completes before the next begins unless noted as parallelizable.

---

## Overview

```mermaid
gantt
    title WhyHub MVP Roadmap
    dateFormat YYYY-MM-DD
    section Foundation
    M1 Project Planning           :done, m1, 2026-06-01, 7d
    M2 Solution Architecture      :m2, after m1, 7d
    M3 Backend Foundation         :m3, after m2, 10d
    section Core
    M4 Authentication             :m4, after m3, 10d
    M5 User Management            :m5, after m4, 7d
    M6 Space Management           :m6, after m4, 10d
    section Features
    M7 Chat                       :m7, after m6, 10d
    M8 Files                      :m8, after m6, 10d
    M9 Notes                      :m9, after m6, 7d
    M10 Tasks                     :m10, after m6, 7d
    section Blockchain
    M11 Blockchain Service        :m11, after m3, 14d
    M12 Explorer                  :m12, after m11, 7d
    section Platform
    M13 Notifications             :m13, after m7, 7d
    M14 Docker                    :m14, after m3, 7d
    M15 CI/CD                     :m15, after m14, 7d
    section Production
    M16 Kubernetes                :m16, after m15, 14d
    M17 Monitoring                :m17, after m14, 10d
    M18 Production Deployment     :m18, after m16, 14d
```

> Timeline is indicative. Milestones 7–10 and 11 can run in parallel after their dependencies complete.

---

## Milestone 1: Project Planning ✅

**Status:** Complete (this milestone)

**Deliverables:**

- [x] Monorepo structure
- [x] Vision, requirements, architecture docs
- [x] ADRs for key decisions
- [x] Coding standards and development workflow
- [x] GitHub templates
- [x] README, LICENSE, CONTRIBUTING

**Exit criteria:** All planning artifacts reviewed and approved before Milestone 2.

---

## Milestone 2: Solution Architecture

**Status:** Complete

**Goal:** Scaffold solution structure without business features.

**Tasks:**

- [x] Initialize `apps/api` .NET 10 solution (SharedKernel, Domain, Application, Infrastructure, Api)
- [x] Test projects (Unit, Integration, Architecture)
- [x] Configure DI, MediatR, FluentValidation pipeline behaviors
- [x] Global exception handling (Problem Details)
- [x] Health check endpoints
- [x] Serilog structured logging
- [x] OpenTelemetry bootstrap
- [x] API versioning, rate limiting, Roslyn analyzers
- [x] Docker Compose (postgres, redis, minio, api)
- [x] GitHub Actions CI
- [ ] Initialize `apps/web` Vite + React + Tailwind (Milestone 2b or parallel) — **done in M4**
- [x] Initialize `apps/blockchain` Rust workspace (Milestone 11)

**Exit criteria:** `dotnet build`, `dotnet test` succeed; health endpoint returns 200.

---

## Milestone 3: Backend Foundation

**Status:** Complete

**Goal:** Database connectivity and persistence infrastructure.

**Tasks:**

- [x] EF Core DbContext and `IApplicationDbContext`
- [x] `AuditableEntity` base type and `User` entity
- [x] Initial migration (`users` table)
- [x] Redis distributed cache integration
- [x] `IUnitOfWork` + `TransactionBehavior` for CQRS commands
- [x] PostgreSQL and Redis health checks
- [x] Auto-migrate on Development startup
- [x] Testcontainers integration tests (`[DockerFact]`)
- [x] `scripts/db-migrate.ps1` and `db-migrate.sh`

**Exit criteria:** `dotnet test` passes; migrations apply when PostgreSQL is available.

---

## Milestone 4: Authentication ✅

**Status:** Complete

**Goal:** Complete auth flows.

**Tasks:**

- [x] Register, login, refresh, logout
- [x] Email verification
- [x] Forgot / reset password
- [x] JWT + refresh token rotation
- [x] Rate limiting on auth endpoints
- [x] Auth integration tests
- [x] Web login/register pages

**Exit criteria:** User can register, verify email, login, refresh token, and logout.

---

## Milestone 5: User Management ✅

**Status:** Complete

**Goal:** Profile and account settings.

**Tasks:**

- [x] Profile CRUD
- [x] Avatar upload (MinIO)
- [x] Settings (timezone, locale)
- [x] Device/session list and revocation
- [x] Activity feed (basic)

**Exit criteria:** User can manage profile and view active sessions.

---

## Milestone 6: Space Management ✅

**Status:** Complete

**Goal:** Workspaces with RBAC.

**Tasks:**

- [x] Create, rename, delete Space
- [x] Invite, accept, decline, remove members
- [x] Role assignment (Owner, Admin, Member, Guest)
- [x] Permission authorization service
- [x] Ownership transfer
- [x] Space UI (list, create, settings, members)

**Exit criteria:** Full invite flow works; RBAC integration tests pass.

---

## Milestone 7: Chat ✅

**Goal:** Real-time messaging in Spaces.

**Tasks:**

- [x] Message entity and persistence
- [x] SignalR ChatHub with Redis backplane
- [x] Typing indicators and read receipts
- [x] Message attachments (link to files)
- [x] Chat UI

**Exit criteria:** Two users in a Space can exchange messages in real time.

---

## Milestone 8: Files ✅

**Goal:** File storage with encryption.

**Tasks:**

- [x] MinIO integration
- [x] Upload/download with progress
- [x] Folder hierarchy
- [x] Server-side envelope encryption
- [x] File versioning
- [x] Files UI

**Exit criteria:** User can upload, organize, download, and version files.

---

## Milestone 9: Notes ✅

**Goal:** Collaborative notes with history.

**Tasks:**

- [x] Note CRUD with Markdown
- [x] Autosave (debounced PATCH)
- [x] Version history
- [x] Notes UI with editor

**Exit criteria:** Notes autosave and version history is viewable.

---

## Milestone 10: Tasks ✅

**Goal:** Kanban task board.

**Tasks:**

- [x] Task CRUD
- [x] Status columns and drag-and-drop
- [x] Due dates, priority, assignments
- [x] Kanban UI

**Exit criteria:** Team can manage tasks on a shared board.

---

## Milestone 11: Blockchain Service ✅

**Status:** Complete

**Goal:** Audit anchoring (no P2P/consensus).

**Tasks:**

- [x] Wallet generation (Ed25519)
- [x] Transaction hashing and signing
- [x] Block creation and validation
- [x] REST API for API integration (`apps/blockchain`)
- [x] Outbox worker in API for async anchoring
- [x] Audit event pipeline

**Exit criteria:** Critical API actions produce anchored audit records verifiable on chain.

---

## Milestone 12: Explorer ✅

**Status:** Complete

**Goal:** Blockchain explorer UI and verification API.

**Tasks:**

- [x] Explorer REST endpoints (blocks, transactions)
- [x] Verify hash endpoint
- [x] Web explorer page
- [x] Space audit log links to chain records

**Exit criteria:** User can browse blocks and verify audit integrity.

---

## Milestone 13: Notifications ✅

**Status:** Complete

**Goal:** In-app and email notifications.

**Tasks:**

- [x] Notification entity and API
- [x] Email provider integration
- [x] In-app notification bell UI
- [x] Events: invites, mentions, task assignments

**Exit criteria:** Users receive notifications for key events.

---

## Milestone 14: Docker ✅

**Status:** Complete

**Goal:** Full local stack via Docker Compose.

**Tasks:**

- [x] Dockerfiles for api, web, blockchain
- [x] `docker-compose.yml` with all services
- [x] `.env.example` with documented variables
- [x] One-command local startup

**Exit criteria:** Fresh clone runs with `docker compose up`.

---

## Milestone 15: CI/CD

**Goal:** Automated build, test, and publish.

**Tasks:**

- [ ] GitHub Actions: build + test on PR
- [ ] Docker image build and push
- [ ] Dependabot configuration
- [ ] Branch protection rules documented

**Exit criteria:** PRs trigger CI; main builds Docker images.

---

## Milestone 16: Kubernetes

**Goal:** K8s deployment manifests (post-MVP).

**Tasks:**

- [ ] Helm chart or Kustomize overlays
- [ ] Ingress, secrets, configmaps
- [ ] Horizontal pod autoscaling for API

---

## Milestone 17: Monitoring

**Goal:** Observability stack.

**Tasks:**

- [ ] Prometheus metrics endpoints
- [ ] Grafana dashboards
- [ ] Alerting rules
- [ ] Log aggregation guidance

---

## Milestone 18: Production Deployment

**Goal:** Cloud deployment.

**Tasks:**

- [ ] Terraform modules
- [ ] Managed PostgreSQL, Redis, S3
- [ ] TLS certificates
- [ ] Backup and disaster recovery runbook

---

## Parallelization Matrix

| After completing… | Can start in parallel |
|-------------------|----------------------|
| M3 Backend Foundation | M11 Blockchain, M14 Docker |
| M6 Space Management | M7 Chat, M8 Files, M9 Notes, M10 Tasks |
| M7+ | M13 Notifications |

---

## Risk Register

| Risk | Impact | Mitigation |
|------|--------|------------|
| Blockchain scope creep | High | ADR locks v1 to audit anchoring only |
| SignalR scale issues | Medium | Redis backplane from M7 |
| File encryption complexity | Medium | Server-side envelope encryption for MVP |
| Large PRs slow review | Medium | Vertical slices; PR size limits |

---

## Related Documents

- [Vision.md](Vision.md)
- [Requirements.md](Requirements.md)
- [Architecture.md](Architecture.md)
- [DevelopmentWorkflow.md](DevelopmentWorkflow.md)
