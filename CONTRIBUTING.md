# Contributing to WhyHub

Thank you for contributing to WhyHub. This project follows production engineering practices from day one.

## Before You Start

1. Read [docs/DevelopmentWorkflow.md](docs/DevelopmentWorkflow.md)
2. Read [docs/CodingStandards.md](docs/CodingStandards.md)
3. Review relevant [ADRs](docs/adr/) before proposing architectural changes

## Branching Strategy

We use **GitHub Flow** with protected `main`:

| Branch | Purpose |
|--------|---------|
| `main` | Production-ready code; always deployable |
| `feature/<ticket>-<short-description>` | New features |
| `fix/<ticket>-<short-description>` | Bug fixes |
| `chore/<short-description>` | Tooling, docs, refactors without behavior change |
| `release/<version>` | Release preparation (later) |

### Rules

- Branch from latest `main`
- Keep branches short-lived (target &lt; 3 days)
- One logical change per pull request
- Rebase or merge `main` before opening a PR if your branch is stale
- Delete branches after merge

## Commit Messages

We use [Conventional Commits](https://www.conventionalcommits.org/):

```
<type>(<scope>): <description>

[optional body]

[optional footer(s)]
```

### Types

| Type | When to use |
|------|-------------|
| `feat` | New feature |
| `fix` | Bug fix |
| `docs` | Documentation only |
| `style` | Formatting, no logic change |
| `refactor` | Code change without feature/fix |
| `perf` | Performance improvement |
| `test` | Adding or updating tests |
| `build` | Build system or dependencies |
| `ci` | CI/CD changes |
| `chore` | Maintenance tasks |

### Scopes (examples)

`api`, `web`, `blockchain`, `auth`, `spaces`, `chat`, `files`, `infra`, `docs`

### Examples

```
feat(auth): add refresh token rotation endpoint
fix(spaces): enforce membership check on space delete
docs(adr): add ADR for audit anchoring blockchain
ci(api): add integration test workflow
```

## Pull Requests

1. Fill out the PR template completely
2. Link related issues (`Closes #123`)
3. Ensure CI passes
4. Request review from at least one maintainer
5. Squash merge to `main` (default)

### PR Size Guidelines

- Prefer PRs under 400 lines of meaningful change
- Split large features into stacked or sequential PRs
- Include tests for behavioral changes

## Code Review Expectations

Reviewers check for:

- Alignment with architecture and ADRs
- Security (authz, input validation, secrets)
- Test coverage for critical paths
- Logging and error handling
- No hardcoded configuration values

## Reporting Issues

Use GitHub issue templates:

- **Bug Report** — reproducible defects
- **Feature Request** — new capability proposals
- **Architecture Discussion** — design questions requiring ADR

## Architecture Changes

Significant design changes require a new ADR in `docs/adr/` before implementation. See existing ADRs for format.

## Local Development

Development setup instructions will be added when application scaffolding lands in Milestone 2+. Until then, contributions are limited to documentation and planning artifacts.

## Code of Conduct

Be respectful, constructive, and professional. Challenge ideas, not people.
