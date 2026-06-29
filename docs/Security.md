# WhyHub Security Model

This document defines the security architecture, controls, threat mitigations, and future scalability considerations for WhyHub.

---

## Security Objectives

1. **Confidentiality** — Users access only data permitted by their Space role
2. **Integrity** — Critical actions are auditable and hash-anchored
3. **Availability** — Rate limiting and graceful degradation protect services
4. **Accountability** — Every sensitive action logs actor, resource, and outcome
5. **Fail secure** — Authorization errors deny access; no information leakage

---

## Threat Model (STRIDE Summary)

| Threat | Vector | Mitigation |
|--------|--------|------------|
| Spoofing | Stolen credentials | Strong password hashing, refresh rotation, rate limiting |
| Tampering | Modified audit logs | Blockchain hash chain; append-only audit store |
| Repudiation | User denies action | Signed audit transactions with actor ID |
| Information disclosure | IDOR, JWT leakage | Space-scoped queries, short JWT TTL, HttpOnly cookies |
| Denial of service | Auth brute force, upload flood | Rate limiting, file size caps, WAF (production) |
| Elevation of privilege | Role manipulation | Server-side RBAC; never trust client role claims |

---

## Authentication

### Password Storage

| Property | Value |
|----------|-------|
| Algorithm | Argon2id (preferred) or bcrypt |
| bcrypt work factor | ≥ 12 |
| Pepper | Application-level secret from environment |

### JWT Access Tokens

| Claim | Purpose |
|-------|---------|
| `sub` | User ID |
| `email` | User email |
| `jti` | Token ID for revocation tracking |
| `iat`, `exp` | Issued at, expiration |

- **Lifetime:** 15 minutes
- **Algorithm:** RS256 or HS256 (RS256 preferred for multi-service future)
- **No sensitive data in payload** — roles are space-scoped, resolved server-side

### Refresh Tokens

- Opaque random tokens (256-bit)
- Stored as hash (SHA-256) in PostgreSQL
- **Rotation on every use** — old token invalidated
- Reuse detection → revoke all user sessions
- Expiration: 7 days (configurable)

### Email Verification

- Required before full account access
- Verification token: single-use, time-limited (24 hours)
- Hashed at rest

### Password Reset

- Time-limited token (1 hour)
- Single use
- Same response for valid/invalid email (prevent enumeration)

### Rate Limiting (Auth Endpoints)

| Endpoint | Limit |
|----------|-------|
| Login | 5 attempts / 15 min / IP + account |
| Register | 3 / hour / IP |
| Password reset | 3 / hour / email |
| Refresh | 30 / min / user |

---

## Authorization (RBAC)

### MVP Roles

| Role | Description |
|------|-------------|
| Owner | Full control; can delete Space and transfer ownership |
| Admin | Manage members and all content |
| Member | Create and edit own content; view all |
| Guest | Read-only access |

### Enforcement Layers

1. **MediatR pipeline behavior** — `IAuthorizationService` checks permission before handler
2. **Repository queries** — Always filter by `SpaceId` + active membership
3. **SignalR hub** — Group join requires membership validation
4. **File download** — Pre-signed URL or streaming through authorized handler

### Extensibility

MVP uses `SpaceRole` enum mapped to static `Permission` sets. Future custom roles add:

```
SpaceRole (custom) → RolePermission[] → Permission enum
```

No breaking changes to handler code — handlers check `Permission`, not role name.

### Anti-Patterns (Forbidden)

- Trusting `role` claim in JWT for space authorization
- Client-side-only permission checks
- Returning 404 instead of 403 for unauthorized resource access (choose consistent policy — we use **403** when user is authenticated but lacks permission; **404** when resource does not exist or user has no membership to avoid enumeration)

---

## Data Protection

### In Transit

- TLS 1.2+ everywhere
- HSTS enabled in production
- Secure WebSocket (WSS) for SignalR

### At Rest

| Data | Protection |
|------|------------|
| Passwords | Argon2id hash |
| Refresh tokens | SHA-256 hash |
| Files (MVP) | AES-256 server-side envelope encryption per Space |
| Database | Encrypted volumes (cloud provider); optional PostgreSQL TDE |
| MinIO | Server-side encryption (SSE-S3) |

### Key Management (MVP)

- Master encryption key from environment / secret store
- Per-space data encryption keys (DEK) wrapped by master key (KEK)
- **Private wallet keys** — Generated client-side or in blockchain service; **never stored in API database**

### Future: Client-Side E2E Encryption

- Space key derived from user key material
- Server stores ciphertext only
- Requires key recovery UX (escrow or mnemonic) — ADR before implementation

---

## Input Validation

- All commands validated via FluentValidation before handler execution
- File uploads: MIME sniffing, size limits, extension allowlist
- Markdown/HTML sanitization for notes (XSS prevention)
- Parameterized queries only (EF Core default)

---

## API Security

| Control | Implementation |
|---------|----------------|
| CORS | Explicit allowed origins per environment |
| CSRF | SameSite cookies; anti-forgery for cookie-based auth |
| Security headers | `X-Content-Type-Options`, `X-Frame-Options`, CSP |
| Error responses | Problem Details without stack traces in production |
| Swagger | Disabled or auth-protected in production |

---

## Audit and Integrity

### Audit Events

Every critical action produces:

```json
{
  "id": "uuid",
  "spaceId": "uuid",
  "actorId": "uuid",
  "action": "file.uploaded",
  "resourceType": "FileItem",
  "resourceId": "uuid",
  "contentHash": "sha256:...",
  "timestamp": "ISO-8601",
  "chainTxId": "optional until anchored"
}
```

### Blockchain Anchoring

- Content hash signed with audit service key (v1) or user wallet key (future)
- Blocks linked via previous block hash
- Independent verification via Explorer API

### Why not database-only audit?

Database admins can mutate rows. Hash chain provides **independent verifiability** when blockchain store is separately operated.

---

## Secrets Management

| Environment | Approach |
|-------------|----------|
| Local dev | `.env` files (gitignored); `.env.example` committed |
| CI | GitHub Actions secrets |
| Production | AWS Secrets Manager / Azure Key Vault / HashiCorp Vault |

**Never commit:** connection strings, JWT signing keys, encryption keys, API keys.

---

## Dependency Security

- Dependabot enabled on GitHub
- `dotnet list package --vulnerable` in CI
- `cargo audit` for Rust blockchain service
- Container image scanning (Trivy) in CI/CD milestone

---

## Security Testing

| Type | When |
|------|------|
| Unit tests | Permission handler logic |
| Integration tests | Auth flows, IDOR attempts, role boundaries |
| OWASP ZAP scan | Pre-production (manual or CI) |

---

## Incident Response (Outline)

1. Revoke compromised refresh tokens (user or global)
2. Rotate JWT signing keys
3. Review audit logs for anomalous access
4. Notify affected users if data breach confirmed

---

## Compliance Considerations (Future)

- GDPR: data export, right to deletion
- SOC 2: audit logging, access controls
- Not in MVP scope but architecture supports export via API

---

## Related Documents

- [Architecture.md](Architecture.md)
- [Requirements.md](Requirements.md)
- [adr/005-rbac-extensible-roles.md](adr/005-rbac-extensible-roles.md)
- [adr/002-blockchain-audit-anchoring.md](adr/002-blockchain-audit-anchoring.md)
