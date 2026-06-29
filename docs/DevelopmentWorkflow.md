# WhyHub Development Workflow

This document defines branching strategy, commit conventions, pull request process, and release workflow.

---

## Workflow Overview

WhyHub uses **GitHub Flow**:

```mermaid
flowchart LR
    MAIN[main] --> FEAT[feature branch]
    FEAT --> PR[Pull Request]
    PR --> REVIEW[Code Review]
    REVIEW --> CI[CI Checks]
    CI --> MERGE[Squash Merge]
    MERGE --> MAIN
```

---

## Branching Strategy

### Main Branch

- `main` is always deployable
- Protected: require PR, passing CI, 1 approval
- No direct commits (except emergency hotfix process)

### Branch Naming

```
<type>/<ticket>-<short-description>
```

| Type | Example |
|------|---------|
| `feature/` | `feature/WH-42-space-invitations` |
| `fix/` | `fix/WH-58-refresh-token-rotation` |
| `chore/` | `chore/update-dependencies` |
| `docs/` | `docs/adr-blockchain-scope` |

- Use lowercase and hyphens
- Include ticket ID when using issue tracker
- Keep description under 50 characters

### Long-Running Branches

Avoid `develop` branch. Integrate frequently to `main` via small PRs.

### Hotfixes

```
fix/WH-99-critical-auth-bug
```

Branch from `main` → fix → PR → merge → deploy.

---

## Conventional Commits

Every commit must follow [Conventional Commits 1.0](https://www.conventionalcommits.org/):

```
<type>(<scope>): <description>

[optional body]

[optional footer]
```

### Types

| Type | Description |
|------|-------------|
| `feat` | New feature |
| `fix` | Bug fix |
| `docs` | Documentation |
| `style` | Formatting only |
| `refactor` | Neither feat nor fix |
| `perf` | Performance |
| `test` | Tests |
| `build` | Build system |
| `ci` | CI configuration |
| `chore` | Maintenance |

### Scopes

`api`, `web`, `blockchain`, `auth`, `spaces`, `chat`, `files`, `notes`, `tasks`, `infra`, `docs`, `contracts`, `ui`

### Breaking Changes

```
feat(api)!: change space member role enum values

BREAKING CHANGE: Guest role renamed to Viewer in API responses.
```

### Rules

- Imperative mood: "add" not "added"
- No period at end of subject line
- Subject ≤ 72 characters
- Body explains **why**, not just what

---

## Pull Request Process

### Before Opening

1. Rebase on latest `main`
2. Run tests locally
3. Self-review the diff
4. Update documentation if behavior changed

### PR Requirements

- Fill PR template completely
- Link issues: `Closes #42`
- One logical change per PR
- Target size: &lt; 400 lines (exceptions need justification)

### Review SLA

- First review within 24 hours (async project)
- Author responds to feedback within 48 hours

### Merge Strategy

- **Squash merge** to `main` (default)
- Squash commit message = PR title (Conventional Commit format)

### After Merge

- Delete feature branch
- Verify CI on `main` passes

---

## Milestone Workflow

Each milestone follows:

```mermaid
flowchart TD
    PLAN[Plan + ADR if needed] --> IMPL[Implement]
    IMPL --> TEST[Test]
    TEST --> DOC[Update docs]
    DOC --> PR[PR to main]
    PR --> REVIEW[Review + merge]
    REVIEW --> DEMO[Demo / checkpoint]
```

1. **Plan** — Confirm scope; write ADR for architectural decisions
2. **Implement** — Feature branch; small commits
3. **Test** — Unit + integration tests
4. **Document** — API docs, README updates
5. **Review** — PR with template
6. **Checkpoint** — User approval before next milestone

---

## Local Development (Coming Milestone 2+)

```bash
# Infrastructure
docker compose -f infra/docker/docker-compose.yml up -d

# API
cd apps/api && dotnet run

# Web
cd apps/web && npm run dev

# Blockchain
cd apps/blockchain && cargo run
```

Environment files:

- Copy `.env.example` → `.env` (never commit `.env`)

---

## CI Pipeline (Planned — Milestone 15)

| Stage | Checks |
|-------|--------|
| Lint | `dotnet format`, ESLint, `clippy` |
| Build | API, web, blockchain |
| Test | Unit + integration |
| Security | `dotnet list package --vulnerable`, `cargo audit` |
| Docker | Build images |

PRs cannot merge if CI fails.

---

## Release Process (Future)

1. Create `release/v1.0.0` branch
2. Version bump in relevant files
3. Changelog from Conventional Commits (`git log`)
4. Tag `v1.0.0` on merge
5. Deploy via GitHub Actions

---

## Issue Tracking

| Label | Use |
|-------|-----|
| `type:feature` | New capability |
| `type:bug` | Defect |
| `type:docs` | Documentation |
| `type:architecture` | Design discussion |
| `priority:p0` | MVP blocker |
| `milestone:M4` | Maps to roadmap milestone |

---

## Architecture Changes

Significant changes require ADR **before** implementation:

1. Draft ADR in `docs/adr/`
2. PR for ADR review
3. Implement after approval

---

## Related Documents

- [CONTRIBUTING.md](../CONTRIBUTING.md)
- [CodingStandards.md](CodingStandards.md)
- [Roadmap.md](Roadmap.md)
