# WhyHub API Standards

This document defines REST API conventions, versioning, error handling, pagination, and documentation requirements for WhyHub.

---

## General Principles

1. **RESTful** — Resources as nouns; HTTP verbs express actions
2. **Versioned** — URL-based versioning (`/api/v1/`)
3. **Consistent** — Uniform response envelopes and error format
4. **Documented** — OpenAPI 3.1 spec generated from code + published
5. **Secure by default** — All endpoints except auth/public require JWT

---

## Base URL

| Environment | Base URL |
|-------------|----------|
| Local | `https://localhost:5001/api/v1` |
| Staging | `https://api.staging.whyhub.dev/api/v1` |
| Production | `https://api.whyhub.dev/api/v1` |

SignalR hub: `/hubs/v1/chat`

Blockchain explorer API: separate service at `/api/v1/explorer` (Rust service)

---

## Authentication

```http
Authorization: Bearer <access_token>
```

Public endpoints (no auth required):

- `POST /auth/register`
- `POST /auth/login`
- `POST /auth/refresh`
- `POST /auth/forgot-password`
- `POST /auth/reset-password`
- `GET /health`
- `GET /health/ready`

---

## HTTP Methods

| Method | Usage | Idempotent |
|--------|-------|------------|
| GET | Retrieve resource(s) | Yes |
| POST | Create resource or action | No |
| PUT | Full replace | Yes |
| PATCH | Partial update | No |
| DELETE | Remove resource | Yes |

### Action endpoints

Non-CRUD actions use POST with verb in path:

```
POST /api/v1/spaces/{spaceId}/invitations/{id}/accept
POST /api/v1/auth/logout
```

---

## URL Conventions

- **Plural nouns:** `/spaces`, `/notes`, `/tasks`
- **kebab-case:** `/forgot-password`
- **Nested resources:** `/spaces/{spaceId}/messages`
- **Max nesting depth:** 2 levels (prefer query params beyond that)

### Examples

```
GET    /api/v1/spaces
POST   /api/v1/spaces
GET    /api/v1/spaces/{spaceId}
PATCH  /api/v1/spaces/{spaceId}
DELETE /api/v1/spaces/{spaceId}

GET    /api/v1/spaces/{spaceId}/members
POST   /api/v1/spaces/{spaceId}/invitations

GET    /api/v1/spaces/{spaceId}/messages?page=1&pageSize=50
POST   /api/v1/spaces/{spaceId}/messages
```

---

## Request Format

- **Content-Type:** `application/json` (UTF-8)
- **File upload:** `multipart/form-data`
- **Date/time:** ISO 8601 UTC (`2026-06-30T12:00:00Z`)
- **IDs:** UUID v4 strings

### Example request body

```json
{
  "name": "My Private Space",
  "description": "Project workspace"
}
```

---

## Response Format

### Success — Single resource

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "My Private Space",
  "ownerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "createdAt": "2026-06-30T12:00:00Z"
}
```

### Success — Collection with pagination

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalCount": 142,
  "totalPages": 8,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

### HTTP Status Codes

| Code | Usage |
|------|-------|
| 200 | Success (GET, PATCH, PUT) |
| 201 | Created (POST) — include `Location` header |
| 204 | Success with no body (DELETE) |
| 400 | Validation error |
| 401 | Missing or invalid authentication |
| 403 | Authenticated but not authorized |
| 404 | Resource not found |
| 409 | Conflict (duplicate email, stale version) |
| 422 | Semantic validation failure |
| 429 | Rate limit exceeded |
| 500 | Unexpected server error |
| 503 | Service unavailable |

---

## Error Responses (RFC 7807 Problem Details)

All errors return `application/problem+json`:

```json
{
  "type": "https://whyhub.dev/errors/validation",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "See errors for details.",
  "instance": "/api/v1/spaces",
  "traceId": "00-abc123-def456-00",
  "errors": {
    "name": ["Name is required.", "Name must not exceed 100 characters."]
  }
}
```

### Standard error types

| type | status | When |
|------|--------|------|
| `validation` | 400 | FluentValidation failures |
| `unauthorized` | 401 | Invalid/expired JWT |
| `forbidden` | 403 | RBAC denial |
| `not-found` | 404 | Resource missing |
| `conflict` | 409 | Duplicate or concurrency conflict |
| `rate-limited` | 429 | Too many requests |
| `internal` | 500 | Unhandled exception (no stack in prod) |

---

## Pagination

Query parameters:

| Param | Default | Max |
|-------|---------|-----|
| `page` | 1 | — |
| `pageSize` | 20 | 100 |

```
GET /api/v1/spaces/{spaceId}/messages?page=2&pageSize=50
```

### Cursor pagination (future)

For high-volume chat, migrate to `cursor` + `limit` without breaking v1 clients.

---

## Filtering and Sorting

```
GET /api/v1/spaces/{spaceId}/tasks?status=todo,in-progress&sort=dueDate:asc
```

| Param | Format |
|-------|--------|
| `status` | Comma-separated allowed values |
| `sort` | `field:asc` or `field:desc` |
| `search` | Full-text query (when search service exists) |

---

## Versioning

- **URL path versioning:** `/api/v1/`, `/api/v2/`
- Breaking changes require new major version
- Non-breaking additions (new optional fields) allowed in same version
- Deprecation header: `Sunset: Sat, 01 Jan 2028 00:00:00 GMT`

---

## Idempotency

Write endpoints that may be retried accept:

```http
Idempotency-Key: <uuid>
```

Stored in Redis with 24-hour TTL. Duplicate requests return original response.

Apply to: file upload init, invitation send, payment (future).

---

## Correlation

All responses include:

```http
X-Correlation-Id: <uuid>
```

Clients may send `X-Correlation-Id` to trace requests across services.

---

## OpenAPI / Swagger

- Generated via Swashbuckle at development time
- Spec exported to `docs/api/openapi.yaml` on release
- Shared types published to `packages/contracts` for TypeScript generation

### Controller requirements

- XML documentation on public endpoints
- `[ProducesResponseType]` attributes for all status codes
- Example values in schema where helpful

---

## SignalR Conventions

| Hub | Path | Groups |
|-----|------|--------|
| ChatHub | `/hubs/v1/chat` | `space:{spaceId}` |

### Client → Server methods

- `SendMessage(spaceId, content)`
- `Typing(spaceId, isTyping)`
- `MarkRead(spaceId, messageId)`

### Server → Client events

- `ReceiveMessage`
- `UserTyping`
- `MessageRead`
- `UserJoined` / `UserLeft`

---

## Blockchain Explorer API (Rust Service)

Separate OpenAPI spec. Example endpoints:

```
GET  /api/v1/explorer/blocks
GET  /api/v1/explorer/blocks/{hash}
GET  /api/v1/explorer/transactions/{id}
POST /api/v1/explorer/verify
```

---

## API Design Checklist (Per Endpoint)

- [ ] FluentValidation rules defined
- [ ] Authorization policy applied
- [ ] Logging with structured fields
- [ ] Problem Details for all error paths
- [ ] OpenAPI documentation
- [ ] Integration test for happy path + 401/403
- [ ] Audit event emitted (if critical action)

---

## Related Documents

- [Architecture.md](Architecture.md)
- [Security.md](Security.md)
- [CodingStandards.md](CodingStandards.md)
