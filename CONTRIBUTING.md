# Contributing

## Workflow (trunk-based)
- `main` is always releasable and protected: pull request required, at least one **Code Owner** review (`.github/CODEOWNERS`), all CI checks green, branch up to date, linear history (squash merge), no force pushes.
- Branch from `main`, keep branches short-lived (days, not weeks), name them `type/short-description` (`feat/otp-reset`, `fix/rls-leak`).
- Large features ship behind a feature flag (`Microsoft.FeatureManagement`) rather than long-lived branches.
- Every PR follows `.github/pull_request_template.md`, including the Definition of Done.

## Conventional Commits
Format: `type(scope): summary` - imperative, lower case, no trailing period, max 72 characters.

| Type | Use |
|---|---|
| `feat` | new behavior |
| `fix` | bug fix (add a regression test first) |
| `refactor`, `perf` | no behavior change / faster |
| `test`, `docs`, `build`, `ci`, `chore` | supporting work |
| `security` | security fix (also add a regression test) |

Scopes: `domain`, `application`, `infra`, `api`, `identity`, `tenancy`, `attendance`, `deploy`, `docs`. Breaking changes: `feat(api)!:` plus a `BREAKING CHANGE:` footer. Commit messages never contain secrets or personal data.

## Local setup
1. Install the .NET SDK pinned in `global.json` and Docker.
2. `pwsh deploy/dev-up.ps1` starts Postgres, PgBouncer, Redis, Seq, Mailpit, MinIO and LiveKit.
3. `dotnet build Cirvo.slnx` then `dotnet test --solution Cirvo.slnx`.
4. Before pushing: `dotnet format Cirvo.slnx` (CI runs `--verify-no-changes`).

## Engineering rules (summary - details in `Docs/BACKEND_ROADMAP.md` sections 3 and 8)
- Layering is enforced by architecture tests: Domain depends on nothing; Application not on Infrastructure/Api; controllers do not touch EF.
- Handlers return `Result<T>` for expected failures; time comes from `IClock`/`TimeProvider`, never `DateTime.UtcNow`.
- Every tenant-owned entity implements `ITenantScoped`; every new endpoint declares its permission and is added to the authorization matrix and the isolation suite.
- Secrets never enter the repository; use the secret store or environment variables.
- Architecture decisions are recorded as ADRs in `Docs/adr/`; open questions in `Docs/open-decisions.md`.

## Security
Report vulnerabilities privately to the maintainers (do not open a public issue). Every vulnerability gets a failing test before the fix.

## Database migrations
- Local database: `pwsh deploy/dev-up.ps1`, then `pwsh deploy/migrate.ps1` (applies the app and platform migrations as the owner role; the API runs as the low-privilege `cirvo_app` role).
- Change an entity or mapping, then scaffold: `pwsh deploy/migrate.ps1 -Add <Name>`. A test fails if the model and migrations drift.
- A new **tenant** table must call `migrationBuilder.ProtectTenantTable("app", "<table>")` in the migration (organization foreign key + forced row-level security); the isolation tests check every table.
- Production never migrates on startup: CI/CD runs an idempotent SQL bundle (`dotnet ef migrations bundle`) as the owner role.
