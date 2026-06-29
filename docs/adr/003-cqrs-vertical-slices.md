# ADR-003: CQRS with MediatR and Vertical Slices

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

WhyHub has multiple bounded contexts (Auth, Spaces, Chat, Files, Notes, Tasks, Audit) with distinct commands and queries. We need an application layer structure that scales with feature count, keeps concerns separated, and supports cross-cutting behaviors (validation, logging, authorization, transactions).

## Decision

Use **CQRS** implemented with **MediatR**, organized as **vertical slices** by feature:

```
Application/
├── Auth/
│   ├── Commands/Login/
│   └── Queries/GetCurrentUser/
├── Spaces/
│   ├── Commands/CreateSpace/
│   └── Queries/GetSpaceById/
└── Common/
    ├── Behaviors/
    └── Interfaces/
```

Each slice contains:

- Command or Query record
- Handler (`IRequestHandler<T, R>`)
- FluentValidation validator
- DTOs and mappings (AutoMapper or manual)

Pipeline behaviors (order matters):

1. `LoggingBehavior`
2. `ValidationBehavior`
3. `AuthorizationBehavior`
4. `TransactionBehavior` (commands only)

Controllers and SignalR hubs **only dispatch** to MediatR — no business logic.

## Alternatives Considered

### Traditional N-tier (Service classes)

| Pros | Cons |
|------|------|
| Familiar | Services become god classes |
| Simple for CRUD | Cross-cutting concerns duplicated |

**Rejected** — does not scale across many features.

### CQRS with separate Commands/ and Queries/ top-level folders

| Pros | Cons |
|------|------|
| Clear CQRS split | Related code scattered across folders |
| Easy to navigate by type | Hard to understand one feature end-to-end |

**Rejected** — vertical slices keep feature code colocated.

### Minimal API without MediatR

| Pros | Cons |
|------|------|
| Less abstraction | Handlers inline in endpoints |
| Fewer dependencies | Pipeline behaviors harder to compose |

**Rejected** — MediatR pipeline is industry standard for ASP.NET CQRS.

### Event Sourcing for all aggregates

| Pros | Cons |
|------|------|
| Complete history | Massive complexity for MVP |
| Natural audit | Learning curve, replay infrastructure |

**Rejected** — audit events + outbox sufficient for MVP.

## Pros and Cons

### Pros

- Feature folders map to team ownership and milestones
- Pipeline behaviors applied consistently
- Handlers are small, testable units
- Easy to add new features without touching unrelated code
- Strong portfolio signal for senior backend interviews

### Cons

- More files per operation than a simple service method
- MediatR indirection can confuse newcomers
- Must discipline handlers to stay thin

## Future Scalability

- Read models / projections for search service extraction
- Domain event handlers as separate `INotificationHandler<T>` per event
- Split Application assembly by bounded context if compile times grow
- Source generators for boilerplate reduction (optional)

## Related

- [CodingStandards.md](../CodingStandards.md)
- [Architecture.md](../Architecture.md)
