# WhyHub Coding Standards

Production-quality code standards for all WhyHub contributors. These apply from Milestone 2 onward.

---

## General Principles

1. **Clarity over cleverness** — Readable code beats terse code
2. **Single responsibility** — One reason to change per class/function
3. **No hardcoded values** — Use configuration and constants
4. **No duplicated logic** — Extract when used three or more times
5. **Test behavior, not implementation** — Meaningful tests on critical paths

---

## C# / ASP.NET Core

### Naming (Microsoft Conventions)

| Element | Convention | Example |
|---------|------------|---------|
| Classes, records | PascalCase | `CreateSpaceCommand` |
| Interfaces | I + PascalCase | `ISpaceRepository` |
| Methods | PascalCase | `GetSpaceByIdAsync` |
| Private fields | `_camelCase` | `_spaceRepository` |
| Parameters | camelCase | `spaceId` |
| Constants | PascalCase | `MaxPageSize` |
| Async methods | `Async` suffix | `SaveChangesAsync` |

### Project Structure (Vertical Slice)

```
Application/
├── Spaces/
│   ├── Commands/
│   │   ├── CreateSpace/
│   │   │   ├── CreateSpaceCommand.cs
│   │   │   ├── CreateSpaceCommandHandler.cs
│   │   │   └── CreateSpaceCommandValidator.cs
│   ├── Queries/
│   └── Dtos/
```

### Handlers

- One command/query per handler class
- Handlers are `internal` unless testing requires otherwise
- Return `Result<T>` or throw domain exceptions mapped by global handler
- No business logic in controllers — controllers only dispatch MediatR

### Domain Layer Rules

- **Zero dependencies** on EF Core, ASP.NET, or external packages
- Entities enforce invariants in constructors/factory methods
- Use value objects for Email, SpaceSlug, etc.
- Raise domain events for audit-worthy actions

### EF Core

- Fluent configuration in `IEntityTypeConfiguration<T>`
- No lazy loading
- Explicit `Include` only when needed
- Migrations reviewed in PR — no auto-generated noise

### Validation

```csharp
public class CreateSpaceCommandValidator : AbstractValidator<CreateSpaceCommand>
{
    public CreateSpaceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}
```

### Logging

```csharp
_logger.LogInformation(
    "Space {SpaceId} created by user {UserId}",
    space.Id,
    userId);
```

- Never log passwords, tokens, or encryption keys
- Use structured logging (message templates, not string interpolation)

### XML Documentation

Required on:

- Public API controllers and actions
- Public interfaces in shared packages
- Complex domain methods

```csharp
/// <summary>
/// Creates a new private workspace for the authenticated user.
/// </summary>
/// <param name="command">Space creation details.</param>
/// <param name="cancellationToken">Cancellation token.</param>
/// <returns>The created space.</returns>
```

---

## TypeScript / React

### Naming

| Element | Convention | Example |
|---------|------------|---------|
| Components | PascalCase | `SpaceCard.tsx` |
| Hooks | `use` prefix | `useSpaces.ts` |
| Files (components) | PascalCase | `LoginForm.tsx` |
| Files (utilities) | camelCase | `formatDate.ts` |
| Constants | SCREAMING_SNAKE | `MAX_FILE_SIZE` |
| Types/Interfaces | PascalCase | `SpaceMember` |

### Component Structure

```
features/spaces/
├── components/
│   └── SpaceList.tsx
├── hooks/
│   └── useSpaces.ts
├── api/
│   └── spacesApi.ts
├── types/
│   └── space.types.ts
└── pages/
    └── SpacesPage.tsx
```

### Rules

- Functional components only
- Props typed with interfaces (not `any`)
- Server state via React Query — no duplicating in global state
- Colocate feature code in `features/` slices
- Shared UI primitives in `packages/ui`

### API Calls

```typescript
export function useSpaces() {
  return useQuery({
    queryKey: ['spaces'],
    queryFn: () => apiClient.get<Space[]>('/spaces'),
  });
}
```

---

## Rust (Blockchain Service)

### Naming

- Crates: `snake_case` (`whyhub_chain`)
- Types/traits: `PascalCase`
- Functions/variables: `snake_case`

### Structure

```
apps/blockchain/
├── whyhub-core/      # Blocks, txs, crypto
├── whyhub-api/       # gRPC/REST server
└── whyhub-cli/       # Dev tooling
```

### Rules

- `unwrap()` forbidden in production paths — use `?` and proper error types
- Crypto via audited crates (`ed25519-dalek`, `sha2`, `ring`)
- All public functions documented with `///`
- Unit tests in same file (`#[cfg(test)]`)

---

## SQL

- Keywords uppercase: `SELECT`, `WHERE`
- snake_case table and column names
- Always qualify with schema: `public.users`
- No `SELECT *` in application code

---

## Git Commit Standards

See [DevelopmentWorkflow.md](DevelopmentWorkflow.md) — Conventional Commits required.

---

## Code Review Checklist

- [ ] Follows Clean Architecture boundaries
- [ ] Validation and authorization present
- [ ] No secrets or hardcoded config
- [ ] Tests for new behavior
- [ ] Logging on failure paths
- [ ] ADR referenced if architectural change

---

## Tools and Formatting

| Stack | Tool |
|-------|------|
| C# | `dotnet format`, EditorConfig |
| TypeScript | ESLint + Prettier |
| Rust | `rustfmt`, `clippy` |
| All | Pre-commit hooks (Milestone 15) |

`.editorconfig` at repository root enforces baseline formatting.

---

## Anti-Patterns (Do Not)

| Anti-pattern | Why |
|--------------|-----|
| God classes | Hard to test and maintain |
| Anemic domain model | Business rules scattered in handlers |
| Repository for everything | Generic repos hide query intent |
| Logic in controllers | Breaks CQRS and testability |
| `any` in TypeScript | Defeats type safety |
| Catching `Exception` silently | Hides failures |

---

## Related Documents

- [DevelopmentWorkflow.md](DevelopmentWorkflow.md)
- [APIStandards.md](APIStandards.md)
- [Architecture.md](Architecture.md)
