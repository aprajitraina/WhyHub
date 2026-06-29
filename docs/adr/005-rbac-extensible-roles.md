# ADR-005: Four Fixed RBAC Roles with Extensibility

**Status:** Accepted  
**Date:** 2026-06-30  
**Deciders:** WhyHub Core Team

## Context

Spaces need role-based access control for collaboration. MVP must ship quickly with understandable roles. Future enterprise customers may need custom roles and granular permissions without rewriting authorization logic.

## Decision

### MVP: Four fixed roles

| Role | Summary |
|------|---------|
| **Owner** | Full control; delete Space; transfer ownership |
| **Admin** | Manage members and all content |
| **Member** | Create/edit own content; view all |
| **Guest** | Read-only |

Roles stored as enum/string on `space_members.role`.

### Authorization checks permissions, not roles

Handlers and policies check `Permission` values:

```csharp
await _authz.RequireAsync(spaceId, Permission.SpaceMembersInvite, ct);
```

MVP maps roles to static permission sets in code:

```csharp
public static class RolePermissions
{
    public static IReadOnlySet<Permission> For(SpaceRole role) => role switch
    {
        SpaceRole.Owner => OwnerPermissions,
        SpaceRole.Admin => AdminPermissions,
        // ...
    };
}
```

### Future extensibility

Add tables without changing handler code:

```
space_roles (id, space_id, name, is_system)
role_permissions (role_id, permission)
```

System roles (Owner, Admin, Member, Guest) seeded as `is_system = true`. Custom roles added per Space reference the same `Permission` enum.

## Alternatives Considered

### Check role directly in handlers (`if role == Admin`)

| Pros | Cons |
|------|------|
| Fast to write | Breaks when custom roles added |
| Obvious | Duplicated logic everywhere |

**Rejected** — not extensible.

### Full custom RBAC from day one

| Pros | Cons |
|------|------|
| Enterprise ready | UI and admin complexity |
| Flexible | Delays MVP |

**Deferred** — permission engine designed now, custom roles later.

### ABAC (Attribute-Based Access Control)

| Pros | Cons |
|------|------|
| Very flexible | Overkill for MVP |
| Fine-grained | Hard to explain to users |

**Deferred** — consider for document-level sharing rules.

### ACL per resource

| Pros | Cons |
|------|------|
| Per-file permissions | Explosion of ACL rows |
| Google Drive model | Complex UI |

**Deferred** — Space-level RBAC sufficient for MVP.

## Pros and Cons

### Pros

- Four roles are easy to understand and document
- Permission enum enables custom roles later without handler changes
- Integration tests can cover matrix exhaustively
- Guest role supports view-only stakeholders

### Cons

- Enum rename is breaking change (use API versioning)
- Static mapping requires deploy to change system role permissions
- Guest cannot comment — may need "Commenter" role later

## Future Scalability

- Custom `SpaceRole` entities per Space
- Permission inheritance hierarchies
- Resource-level overrides (e.g., private file in shared Space)
- Policy engine (Casbin, OpenFGA) if rules become complex
- Audit log of permission changes

## Permission Matrix (MVP)

| Permission | Owner | Admin | Member | Guest |
|------------|:-----:|:-----:|:------:|:-----:|
| `space:delete` | ✓ | | | |
| `space:settings:write` | ✓ | ✓ | | |
| `space:members:invite` | ✓ | ✓ | | |
| `space:members:remove` | ✓ | ✓ | | |
| `space:members:role` | ✓ | | | |
| `content:create` | ✓ | ✓ | ✓ | |
| `content:edit:own` | ✓ | ✓ | ✓ | |
| `content:edit:any` | ✓ | ✓ | | |
| `content:delete:own` | ✓ | ✓ | ✓ | |
| `content:delete:any` | ✓ | ✓ | | |
| `content:read` | ✓ | ✓ | ✓ | ✓ |
| `audit:read` | ✓ | ✓ | | |

## Related

- [Security.md](../Security.md)
- ADR-004 (Space-Scoped Multi-Tenancy)
