# Cirvo Virtual Office SaaS — Backend Master Plan (.NET 11)

> **Revision 2 — updated with the Figma business audit** (`FIGMA_BUSINESS_AUDIT.md`, `FIGMA_FULL_CONTENT_INVENTORY.md`). The design names the product **Cirvo** (cirvo.app); the repo/roadmap say **Cirvo** — naming is an open decision. Changes from the audit are marked 🆕 and summarized in §1.1.
> Source: `Virtual_Office_SaaS_SRS_v1.pdf` (v1.0, 27 Oct 2026) · Repo: `noureddineosama/cirvo-virtual-office` (currently only a README → greenfield)
> Goal: production-grade, scalable, **multi-tenant** backend using **.NET 11, ASP.NET Core Web API, EF Core, Clean Architecture, SOLID, CQRS, Repository pattern, Hangfire, Scalar, Controllers**.

> ## Progress status (updated 2026-12-19)
> Legend: `[x]` done · `[~]` partially done (note on the line) · `[ ]` not started.
>
> | Phase | Status |
> |---|---|
> | 0 Foundations | 🟢 Engineering complete. What remains needs people, not code: product-owner answers (D-02…D-06 block Phase 2), counsel/hosting decisions, design hand-off, enabling GitHub branch protection, first CI run, Docker stack smoke test. Aspire deferred (ADR-012) |
> | 1 Core building blocks | 🟡 In progress — about 70%; **left:** Wolverine outbox/inbox + spike, Hangfire worker, Redis setup, error catalogue/localization, feature flags, seed data, API conventions doc, RLS integration test |
> | 2 – 14 | ⚪ Not started |
>
> **Architecture change (decided by the product owner):** the backend is a classic **4-layer Clean Architecture** — `Cirvo.Domain`, `Cirvo.Application`, `Cirvo.Infrastructure`, `Cirvo.Api` — with a single `AppDbContext`. The modular-monolith layout in §3 (BuildingBlocks / Modules / Hosts, one DbContext per module) is **superseded**; features are organized as folders inside each layer (e.g. `Application/Features/Pings`). Product name is **Cirvo** (not Worvia).

---

## 0. How to read this document

| Section | Content |
|---|---|
| 1 | Key decisions & deviations from the SRS (+ **1.1 🆕 design-derived requirements from the Figma audit**) |
| 2 | Technology stack (final) |
| 3 | Solution architecture & folder structure |
| 4 | Multi-tenancy strategy |
| 5 | Cross-cutting engineering rules (Clean Code / SOLID / CQRS / Repository) |
| 6 | **Phases 0 → 14** incl. **3b** and **12b** (the actual roadmap, each with tasks, deliverables, exit criteria) · **6.1** release slicing (pilot vs GA) · **6.2** permission matrix · **6.3** state machines · **6.4** event catalogue & World Server ↔ API contracts |
| 7 | Data model (EF Core entities, per module) |
| 8 | API surface (controllers & endpoints) |
| 9 | Background jobs catalogue (Hangfire) |
| 10 | Real-time (World Server) design |
| 11 | Testing strategy |
| 12 | Security checklist |
| 13 | Observability & operations |
| 14 | Scalability plan |
| 15 | Risks, open decisions, Definition of Done |

---

## 1. Key decisions & deviations from the SRS

The SRS suggests **Laravel + Node.js**. You asked for **.NET 11**, so the following mapping applies:

| SRS says | This plan uses | Why |
|---|---|---|
| Laravel modular monolith | **ASP.NET Core 11 modular monolith**, Clean Architecture | Your requirement; SRS §10 itself says "avoid premature microservices" |
| Node.js world server | **Separate ASP.NET Core "World Server"** (SignalR / raw WebSocket) scaled independently, Redis backplane | One language/stack, shared domain contracts; SRS §11 requires movement *not* go through the core API |
| Redis + queue workers | **Redis** (cache, presence, rate limits, SignalR backplane) + **Hangfire** (PostgreSQL storage) | Requested; Hangfire gives retries, dashboards, recurring jobs |
| PostgreSQL | **PostgreSQL 17+** via Npgsql + EF Core 11 | Matches SRS; supports Row-Level Security for tenant defense-in-depth |
| LiveKit | **LiveKit** (server SDK for .NET, webhooks, Egress for recording) | SRS §10 |
| Swagger | **Scalar** (`Scalar.AspNetCore`) over built-in OpenAPI (`Microsoft.AspNetCore.OpenApi`) | "scaler" interpreted as **Scalar** API reference UI |
| MediatR | **`Mediator` (martinothamar, source-generated)** *or* a tiny in-house dispatcher | MediatR is now commercially licensed; keep CQRS without licence risk |

> ⚠️ Assumption to confirm: "scaler" = **Scalar** (OpenAPI docs UI). If you meant a scaling tool (KEDA / Kubernetes HPA), see §14 — it is covered there too.

**Architectural stance:** *Modular monolith + 1 real-time host + 1 media provider.* Not microservices. Modules communicate through in-process contracts and **integration events (outbox)**, so any module can be extracted later.

### 1.1 🆕 Design-derived requirements (from the Figma audit) — what changed in this plan

| # | Requirement found in the design (not in the SRS) | Where it lands |
|---|---|---|
| 1 | **Company registration needs platform approval** (Send request → Pending → Approved/Rejected; sign-in shows pending/rejected notices) | **Phase 3b** (new) |
| 2 | **Students never self-register**; admins create accounts via **bulk SMS invitations** (phone numbers, team, role) | Phase 2 / 3 / 3b |
| 3 | **Teams/cohorts with mentor assignment**; student list status On track / Watching / Below min. / Under review | Phase 3b / 7 |
| 4 | **Attendance policy values:** time zone, **grace 10 min**, **heartbeat 30 s**, **minimum attendance 80 %**, verification window, **reconnect grace window**, idle/breaks flags | Phase 5 / 6 |
| 5 | **Correction requests** by mentors/students (*Request edit / Request review*) → admin queue; admin **Adjust** | Phase 6 / 7 |
| 6 | **Optional sessions** (office hours), holidays, extra sessions, **Saturday-start week**, notify members on schedule change | Phase 5 |
| 7 | **Room access rules:** Public / Members only / Private-invite-only / Guests allowed + mic/camera/screen/recording flags; "N inside" live counts | Phase 4 / 8 |
| 8 | **Access links** created from admin page *and* inside the world; fields: type, room, expiry, cap, host approval, mic/camera/screen/**chat**; statuses **Active / Used / Expired / Revoked**; org-level *guest approval* policy | Phase 4 |
| 9 | **Admin "Revoke sessions"** per member; revoke-all on password change | Phase 2 |
| 10 | **Recording states:** Queued/Pending, Uploading (progress %), Retrying (**attempt n of 5**), Failed (+reason), Uploaded; **students see recordings of their cohort**, mentors only when allowed | Phase 10 |
| 11 | **Plans & entitlements:** Starter $0 · Academy $8 · Institution $14 per seat; monthly/yearly (2 months free); **14-day trial**; usage meters **seats, spaces, recording GB, guest minutes**; invoices PDF; add payment method | Phase 11 |
| 12 | **Notifications** (in-app bell, SMS, email), **global search (⌘K)**, **Arabic/RTL**, per-org time zone & week start | New cross-cutting services (Phase 12b) |
| 13 | **Public website back-office:** contact leads, help-center content, newsletter-free; marketing claims must be real | Phase 12b |
| 14 | **Super Admin console** (wireframes only): organizations, plans, global settings (retention 90 d, session timeout 30 min), system status (API, Media, Recording upload, Storage) | Phase 3b / 13 |
| 15 | **Security copy is a contract:** password policy, OTP TTL 5 min, generic login error, per-number + per-device attempt limits, sessions revoked on password change, staff access logged, auto-deletion by retention policy | Phase 2 / 13 + security tests |

**Contradictions in the design that must be resolved before the affected phase** (details in the audit §8-B): password length (12+ vs 8), OTP length (4 vs 6), Academy "unlimited members" vs seat cap 60, "Not listed" plan cells (CSV export, guest links), retention vs append-only history, upload status naming (Queued vs Pending), guest approval (org policy vs per-link), market (Egypt vs Kuwait in wireframes).

---

## 2. Technology stack

| Concern | Choice |
|---|---|
| Runtime / Language | .NET 11 SDK (11.0.100 is already installed on your machine), C# 15, nullable enabled, warnings-as-errors |
| API | ASP.NET Core Web API — **Controllers** (not minimal APIs), `Asp.Versioning.Mvc`, ProblemDetails (RFC 9457) |
| API docs | Built-in OpenAPI + **Scalar** |
| ORM | EF Core 11 + Npgsql, migrations, compiled models, global query filters |
| Pattern | Clean Architecture, DDD tactical patterns, **CQRS** (commands via EF/repositories, queries via EF projections or Dapper for heavy reports) |
| Repository | Generic `IRepository<T>` + specific repositories + **Unit of Work**; **Specification pattern** (Ardalis.Specification) |
| Validation | FluentValidation (pipeline behavior) |
| Mapping | Mapperly (source-generated, no reflection) |
| Results | `Result<T>` / `Error` types (no exceptions for flow control) |
| Background jobs | **Hangfire** + `Hangfire.PostgreSql`, queues by priority, dashboard behind admin auth |
| Auth | ASP.NET Core Identity *core only* (or custom) + JWT access tokens (short) + rotating refresh tokens, **Argon2id** hashing |
| Authorization | Policy-based + permission-based, tenant-aware handlers |
| Caching | `HybridCache` (L1 memory + L2 Redis) |
| Messaging / Outbox / Inbox | **Wolverine** (`WolverineFx` + `WolverineFx.EntityFrameworkCore` + `WolverineFx.Postgresql`, MIT) as the **integration-event backbone**: transactional **outbox + inbox**, durable local queues, retries, dead-letter queue. Optional RabbitMQ / Azure Service Bus transport later. See §5.1 (ADR-006) |
| Real-time | **SignalR** + Redis backplane (World Server), MessagePack protocol |
| Media | **LiveKit** (tokens, webhooks, Egress → recordings) |
| Storage | S3-compatible / Azure Blob (temp recordings) → Google Drive API v3 resumable upload |
| SMS/OTP | Abstraction `ISmsSender` → Twilio / Vonage / local provider (decision pending, SRS §16) |
| Email | `IEmailSender` → SMTP / SendGrid / Postmark, templates (Fluid/Razor) |
| Billing | `IBillingProvider` → Stripe (default) / Paddle / local gateway; signed webhooks + idempotency |
| Resilience | `Microsoft.Extensions.Http.Resilience` (Polly v8) |
| Rate limiting | Built-in `Microsoft.AspNetCore.RateLimiting` (partitioned by tenant/user/IP) + Redis sliding window for OTP |
| Logging | Serilog → Seq / Loki / Elastic, structured, enriched with `TenantId`, `UserId`, `TraceId` |
| Telemetry | OpenTelemetry (traces, metrics, logs) → OTLP → Grafana/Tempo/Prometheus; Sentry for errors |
| Health | `AspNetCore.HealthChecks.*` (Postgres, Redis, Hangfire, LiveKit, Drive) |
| Testing | xUnit v3, FluentAssertions, NSubstitute, **Testcontainers** (Postgres/Redis), `WebApplicationFactory`, NetArchTest, Respawn, Bogus, **NBomber** (load/stress/spike/soak; k6 fallback), dedicated Security + TenantIsolation suites (§11) |
| Quality | Roslyn analyzers, StyleCop/.editorconfig, SonarAnalyzer, `dotnet format`, Central Package Management, SourceLink |
| Containers / CI | Docker (multi-stage, chiseled images), docker-compose (dev), GitHub Actions, Kubernetes manifests/Helm (prod) |
| Local orchestration | **.NET Aspire** AppHost for dev (Postgres, Redis, LiveKit, Seq) |
| 🆕 Libraries for design-driven features | `libphonenumber-csharp` (E.164, Egypt +20 first) · **NodaTime** (schedules/DST) · `CsvHelper` + ClosedXML (exports) · **QuestPDF** (invoice/receipt PDFs) · Fluid (email/SMS templates) · `Microsoft.Extensions.Localization` (Arabic/English, RTL-aware templates) · `Microsoft.FeatureManagement` (flags: messaging, 2FA, billing gateway) · `pg_trgm` + Postgres FTS (⌘K search) · Cloudflare Turnstile (CAPTCHA) · Google.Apis.Drive.v3 · `Livekit.Server.Sdk.Dotnet` |

---

## 3. Solution architecture

### 3.1 Layers (dependency rule: arrows point inward only)

```
Presentation (Api / WorldServer / Workers)
        │
Infrastructure ─────────┐
        │               ▼
   Application ───► Domain   (Domain depends on nothing)
        ▲
   SharedKernel
```

### 3.2 Folder structure

```
cirvo-virtual-office/
├─ src/
│  ├─ BuildingBlocks/
│  │  ├─ Cirvo.SharedKernel/            # Entity, AggregateRoot, ValueObject, IDomainEvent, Result, Error, Guard, IClock
│  │  ├─ Cirvo.Application.Abstractions/# ICommand, IQuery, handlers, behaviors contracts, ICurrentUser, ITenantContext
│  │  └─ Cirvo.Infrastructure.Core/     # EF base DbContext, interceptors, outbox, tenant filters, repository base
│  ├─ Modules/                            # (each module = Domain / Application / Infrastructure / Contracts)
│  │  ├─ Identity/                       # users, credentials, sessions, OTP, MFA-ready
│  │  ├─ Tenancy/                        # organizations, memberships, roles, teams/cohorts, mentor assignment, invitations, organization & attendance policies
│  │  ├─ Workspaces/                     # workspaces, rooms, maps, access links, invitations
│  │  ├─ Scheduling/                     # schedule rules, sessions, holidays, exceptions
│  │  ├─ Attendance/                     # events, heartbeats, calculation engine, adjustments
│  │  ├─ Reporting/                      # dashboards, reports, exports, report schedules
│  │  ├─ Recordings/                     # recording lifecycle, Drive connection, upload
│  │  ├─ Billing/                        # plans, subscriptions, entitlements, usage metering
│  │  ├─ Audit/                          # append-only audit log
│  │  ├─ Notifications/                  # in-app bell, SMS, email, templates, preferences, delivery log
│  │  ├─ Onboarding/                     # company registration requests, contact leads, help articles (platform scope, no tenant)
│  │  ├─ Platform/                       # super-admin console: org review, global settings, system status, platform KPIs
│  │  ├─ Search/                         # ⌘K global search read models (tenant-scoped)
│  │  └─ Messaging/                      # (P1) DMs & channels
│  ├─ Hosts/
│  │  ├─ Cirvo.Api/                     # Controllers, middleware, DI composition root, Scalar
│  │  ├─ Cirvo.WorldServer/             # SignalR hubs, movement authority, presence, proximity
│  │  ├─ Cirvo.Worker/                  # Hangfire server (jobs) — scales separately from API
│  │  └─ Cirvo.AppHost/                 # Aspire dev orchestration
├─ tests/
│  ├─ Unit/ (per module) · Integration/ · Architecture/ · Security/ · TenantIsolation/ · Contract/ · Load/ (NBomber: smoke, load, stress, spike, soak)
├─ deploy/ (docker, k8s, helm, terraform)
├─ docs/ (ADRs, ERD, threat model, runbooks)
├─ Directory.Build.props · Directory.Packages.props · .editorconfig · global.json · nuget.config
└─ .github/workflows/
```

### 3.3 Per-module layout (identical in every module)

```
Modules/Attendance/
├─ Cirvo.Attendance.Domain/          # aggregates, value objects, domain events, domain services, repository interfaces
├─ Cirvo.Attendance.Application/     # Commands/ Queries/ Handlers/ Validators/ DTOs/ EventHandlers/ Abstractions
├─ Cirvo.Attendance.Infrastructure/  # EF configurations, repositories, jobs, external adapters, DbContext schema "attendance"
└─ Cirvo.Attendance.Contracts/       # public integration events + facade interfaces other modules may use
```

One PostgreSQL schema per module (`identity`, `tenancy`, `attendance`, …), one `DbContext` per module, **no cross-module FKs/joins** — only IDs + contracts. Architecture tests enforce this.

### 3.4 Request pipeline (CQRS)

```
Controller → ISender.Send(command/query)
  → LoggingBehavior
  → TenantResolutionBehavior
  → AuthorizationBehavior   (permission check, server-side — SRS §3)
  → ValidationBehavior      (FluentValidation)
  → IdempotencyBehavior     (commands with Idempotency-Key)
  → TransactionBehavior     (UoW + outbox commit, commands only)
  → CachingBehavior         (queries, opt-in)
  → Handler
```

---

## 4. Multi-tenancy strategy

Tenant = **Organization**. (SRS §11: *no cross-organization data access; test every API family for IDOR*.)

**Model: shared database, shared schema, `TenantId` discriminator** (default plan), with a path to isolated databases for enterprise.

| Layer | Mechanism |
|---|---|
| Resolution | `ITenantContext` resolved from JWT claim `org_id` (+ optional `X-Organization-Id` for users in multiple orgs, validated against membership). Never trusted from client alone. Subdomain (`acme.cirvo.app`) supported as optional resolver. |
| Entity contract | `ITenantScoped { Guid TenantId }` on every tenant-owned entity; set automatically in `SaveChanges` interceptor; **immutable after insert** |
| EF Core | **Global query filter** `e => e.TenantId == _tenant.Id` on all `ITenantScoped` types |
| Database (defense-in-depth) | **PostgreSQL Row-Level Security** policies reading `current_setting('app.tenant_id')`. The value is set with **`SET LOCAL` / `set_config(..., is_local := true)` at the start of every transaction** (never per physical connection), so it is safe behind PgBouncer transaction pooling and cannot leak to the next request. A bug in app code cannot leak across tenants |
| DB roles | Migrations run as a separate **owner role**. The app connects as a dedicated **low-privilege `cirvo_app` role** (not owner, not superuser, no `BYPASSRLS`). Every tenant table has `ENABLE` **and `FORCE ROW LEVEL SECURITY`** so even the table owner is filtered. A separate audited `cirvo_platform` role is used only for platform-admin and migration tooling |
| Keys & constraints | `tenant_id` is part of every primary key / unique constraint / foreign key (composite), so cross-tenant references are impossible at the schema level. `tenant_id` always comes from the authenticated session, **never from the request body** |
| Tenancy model decision (ADR-002) | **Pool model** (shared DB + shared schema + `tenant_id` + RLS) for all plans. **Silo** (dedicated DB) offered only as an enterprise tier or for data-residency / contractual isolation. **Schema-per-tenant is rejected** (migration cost grows linearly with tenant count). Based on AWS pool/silo/bridge guidance and community consensus |
| Repository | Repositories never expose `IgnoreQueryFilters` except an explicit, audited `PlatformAdmin` scope |
| Jobs | Hangfire jobs carry `TenantId` argument; `TenantJobFilter` restores tenant context before execution |
| Cache keys | Always prefixed `t:{tenantId}:` |
| Files / Drive | Per-tenant folder + per-tenant encrypted OAuth credentials |
| Real-time | SignalR groups named `t:{tenantId}:w:{workspaceId}`; hub filter rejects cross-tenant joins |
| Rate limits & quotas | Partitioned by tenant; plan-based (Billing module) |
| Scale-out path | `ITenantConnectionResolver`: big customers → dedicated database/schema (same code, different connection string) |
| Testing | **TenantIsolation test suite**: automated reflection over *every* controller route and every `ITenantScoped` entity; attempts cross-tenant ID guessing (SRS §13.2). Also: **pooled-connection leak test** (run requests for tenants A and B alternately over a single pooled connection / PgBouncer and assert no context bleed) and an **RLS-bypass test** (app role cannot `SELECT` other tenants' rows even with query filters disabled) |

Platform Super Admin: separate role/scope (`platform:*` permissions), every access reason-required and audited (SRS §3).

---

## 5. Cross-cutting engineering rules

**Clean Code**
- Small intention-revealing names; methods ≤ ~20 lines; no magic numbers (use policy objects/constants); no commented-out code.
- No exceptions for expected failures → `Result<T>` with typed `Error` (`Error.NotFound`, `Error.Validation`, `Error.Conflict`, `Error.Forbidden`).
- `IClock` / `TimeProvider` everywhere (never `DateTime.UtcNow`) — essential for attendance tests (SRS §5.3).
- All timestamps stored **UTC** (`timestamptz`); org timezone (IANA id) used only for schedule evaluation and display (SRS §5.3).

**SOLID**
- **S**: one handler per use case. **O**: attendance status rules & billing providers via strategy/policy classes. **L**: repository & provider abstractions are substitutable (in-memory fakes in tests). **I**: narrow interfaces (`IReadRepository<T>`, `IUnitOfWork`, `ISmsSender`). **D**: Domain/Application depend on abstractions; Infrastructure implements them; composition root only in hosts.

**CQRS**
- Commands: change state through aggregates + repositories + UoW; return `Result`/ID.
- Queries: read models via EF `AsNoTracking` projections / Dapper SQL; never load aggregates; paginated (keyset where large).
- Domain events (in-process, same transaction) → integration events (outbox, async, idempotent consumers).

### 5.1 Outbox / Inbox decision (ADR-006) — Wolverine

**Options compared** (from research; verify licences/TFMs at implementation time):

| Option | Outbox + Inbox | Licence | Fit for this project |
|---|---|---|---|
| **Wolverine** (JasperFx) | ✅ built-in, EF Core + PostgreSQL, durable local & external queues, retries, DLQ | MIT | ✅ **Chosen** — richest durable messaging for a modular monolith; no commercial risk; can add RabbitMQ/ASB later without changing handlers |
| MassTransit | ✅ EF Core outbox | v9 moved to **commercial**; v8 maintenance ends after 2026 | ❌ licensing risk |
| Custom (hand-rolled) | You build/maintain it | n/a | ⚠️ **Fallback only** (keep the table design below compatible) |
| CAP | ✅ | — | Not evaluated (no reliable sources found) |

**How Wolverine is used here (scope is deliberately narrow):**
- Wolverine owns **integration events only** (cross-module + external): `IMessageBus`/`IDbContextOutbox<TDbContext>` publishes inside the **same EF transaction** as the aggregate change → rows in the outbox table → relayed after commit → consumers are protected by the **inbox** (dedupe on message id ⇒ idempotent, exactly-once *effect*).
- **Commands/queries stay on our own CQRS pipeline** (`Mediator` source-gen + behaviors, Controllers, repositories). Wolverine is *not* used as the HTTP/command mediator, so Clean Architecture + Repository + Controllers remain as specified. Rule: *one dispatcher per concern* — commands/queries = Mediator, integration events = Wolverine. An architecture test forbids Wolverine types in Domain and in controllers.
- Controllers/Application never reference Wolverine directly; they depend on `IIntegrationEventPublisher` (Application abstraction) whose Infrastructure implementation wraps `IDbContextOutbox`. Per Wolverine docs, using the outbox outside Wolverine handlers requires `IDbContextOutboxFactory`/`IDbContextOutbox` — hence the wrapper.
- **Hangfire is kept** for scheduled/recurring/long-running jobs (summaries, exports, Drive upload, retention). Wolverine does *not* replace it; it handles message durability and retries only. No job logic is duplicated across both.
- **Multi-tenancy:** we use the *pool* model (one shared DB), so Wolverine's per-tenant-database outbox feature is **not needed now**; it remains available for silo-tier tenants (Wolverine can run a separate outbox/inbox per tenant database). Every message carries `TenantId` in its envelope headers; a Wolverine middleware restores `ITenantContext` (and the RLS `set_config`) before each handler runs.
- **RLS caveat:** Wolverine's own tables (`wolverine_*`, in a dedicated `messaging` schema) are *not* tenant-scoped, so they are **excluded from RLS** and granted to the app role explicitly; message payloads are tenant-tagged and handlers run under the restored tenant context.
- **Gate / risk:** Phase 1 begins with a **time-boxed spike (≤ 2 days)**: confirm WolverineFx targets **.NET 11** (NuGet pages reviewed did not list target frameworks; Wolverine 6.x was reported for .NET 9/10 and 7.x is in alpha), confirm EF Core 11 + Npgsql compatibility, and verify behavior under PgBouncer. **If the spike fails → fall back to the custom outbox/inbox** (tables in §7), implemented behind the same `IIntegrationEventPublisher` abstraction so the swap is invisible to the rest of the code.

**Repository pattern**
- `IRepository<TAggregate>`: `GetByIdAsync`, `ListAsync(spec)`, `AddAsync`, `Remove`, `FirstOrDefaultAsync(spec)`; only for aggregate roots.
- `IUnitOfWork.SaveChangesAsync` is called only by `TransactionBehavior`.
- Read side uses `IReadDbContext`/query services (not repositories) for flexible projections.
- Specifications encapsulate filters (e.g. `ActiveMembersInOrgSpec`).

**Architecture tests (NetArchTest)** fail the build if: Domain references Infrastructure; module A references module B's internals; controllers reference EF; handlers reference `HttpContext`.

---

## 6. THE PHASES

> Each phase = shippable increment. Estimated for a team of 2–3 backend engineers. SRS §14 allows 8 weeks "for a small team, not a guarantee"; recording + real-time media plus the design-derived scope (Phase 3b, 12b) push it to **~18 weeks** for pilot readiness (see §6.1 for what the pilot includes). Phases marked 🔴 are critical path.

### Phase 0 — Foundations & Governance (Week 1) 🔴 — 🟢 ENGINEERING COMPLETE (decisions pending)

**Objective:** Everything needed so the team can ship safely from day one. (SRS App. A #1, Sprint 1.)

Tasks
- [x] Create solution, `global.json` (pin SDK 11.0.x), `Directory.Build.props` (nullable, analyzers, warnings-as-errors, deterministic builds), `Directory.Packages.props` (central package mgmt), `.editorconfig`. *(Phase 1 uses 4 layers: Domain, Application, Infrastructure, Api — see status block)*
- [x] Branching: trunk-based + PR required; Conventional Commits; CODEOWNERS; PR template with DoD checklist (SRS §17). *(`CONTRIBUTING.md`, `.github/CODEOWNERS`, `.github/pull_request_template.md`; enabling branch protection in GitHub settings is a one-time manual step)*
- [x] CI (GitHub Actions): restore → build → format check → tests (unit, architecture, security, tenant-isolation) → vulnerable-package gate, gitleaks, CodeQL, Docker build + Trivy; scheduled nightly/weekly workflow for ZAP + load. *(`.github/workflows/ci.yml`, `nightly.yml`. Not yet run on GitHub — the repo is not under git/GitHub yet. Coverage gate ≥ 80 % pending: add `Microsoft.Testing.Extensions.CodeCoverage`. Integration tests with Testcontainers arrive with Phase 1.)*
- [x] Create empty test projects now so every later phase just adds to them: `tests/Cirvo.SecurityTests`, `tests/Cirvo.TenantIsolationTests`, `tests/Cirvo.LoadTests` *(Security + Isolation have first real tests; LoadTests is an empty host — runner gated by ADR-013)*.
- [x] CD skeleton: `.github/workflows/cd.yml` builds one chiseled image per commit (SBOM + provenance) and promotes dev → staging → prod via GitHub Environments with OIDC; secrets via GitHub Environments + cloud secret manager, none in repo. *(deploy job bodies are placeholders until the hosting platform is chosen — ADR-014)*
- [~] `docker-compose` + **Aspire AppHost**: Postgres, PgBouncer (transaction mode), Redis, LiveKit, Seq, Mailpit, MinIO with one command `pwsh deploy/dev-up.ps1`. *(Compose file validates with `docker compose config`; not started/tested end to end because Docker Desktop was not running. **Aspire deferred** — ADR-012/spike S-06.)*
- [x] ADR folder `Docs/adr/`: ADR-001…014 written (001–006, 012 Accepted; 007–011, 013, 014 **Proposed** — recommendations awaiting the product owner, see `Docs/open-decisions.md`).
- [~] **SRS §16 open decisions logged** with owner, recommendation and needed-by phase in `Docs/open-decisions.md` (30 items). **Not resolved** — D-02…D-06 block Phase 2 and need the product owner.
- [x] Threat model (STRIDE) `Docs/threat-model.md` + ERD v1 `Docs/erd-v1.md`.
- [x] 🆕 **Product naming & branding decision** **DECIDED: Cirvo** (namespaces `Cirvo.*`), domains (`cirvo.app`, link prefixes `/w /g /i /p`), repo name, email senders — rename is cheap now, expensive later.
- [~] 🆕 **Compliance & hosting:** `Docs/compliance-and-hosting.md` lists the questions for counsel, engineering defaults and hosting decision order. **Legal/region answers still required (not engineering's to decide).**
- [~] 🆕 **Design hand-off gate:** `Docs/design-handoff.md` lists blocking screens (H-01…H-05) and contradictions (C-01…C-11) with owners. **Needs sending to design; gate stays closed for Phase 3b until answered.**
- [x] 🆕 **Spike list kept visible:** `Docs/spikes.md` (S-01…S-07) with time-boxes, pass criteria and fallbacks.

**Exit criteria:** `dotnet build` green in CI on empty skeleton; Aspire starts full dev stack with one command; ADRs merged; open decisions logged with owners.

---

### Phase 1 — Core Architecture & Building Blocks (Week 2) 🔴 — 🟡 IN PROGRESS

Tasks
- [x] **SharedKernel**: `Entity<TId>`, `AggregateRoot`, `ValueObject`, `IDomainEvent`, `Result<T>`, `Error`, `Guard`, `IAuditable`, `ISoftDeletable`, `ITenantScoped`, strongly-typed IDs (`UserId`, `OrganizationId` … as `readonly record struct`, UUIDv7 via `Guid.CreateVersion7()`).
- [x] **Application abstractions**: `ICommand<T>`, `IQuery<T>`, handlers, pipeline behaviors (Logging, Validation, Authorization, Transaction, Idempotency, Caching). *(all six behaviors implemented)*
- [~] **EF Core base**: `ModuleDbContext` base class, `AuditableEntityInterceptor`, `TenantInterceptor`, `DomainEventsInterceptor`, `OutboxInterceptor`, `SoftDeleteInterceptor`, `RlsConnectionInterceptor`, naming convention `snake_case`, `xmin`/row-version concurrency token. *(done: single `AppDbContext`, Auditable/Tenant/SoftDelete/DomainEvents/RlsTransaction interceptors, snake_case, `xmin`; missing: OutboxInterceptor)*
- [x] Generic repository, Unit of Work, Specification support.
- [~] **Outbox/Inbox (Wolverine, ADR-006)**:
  - [ ] **Spike first (≤ 2 days):** Wolverine on .NET 11 + EF Core 11 + Npgsql + PgBouncer; decide go / fallback-to-custom.
  - [ ] Configure `UseWolverine()` with `PersistMessagesWithPostgresql(...)` (schema `messaging`) + `UseEntityFrameworkCoreTransactions()`; `AutoApplyTransactions` off — transactions stay owned by our `TransactionBehavior`.
  - [ ] `IIntegrationEventPublisher` abstraction (Application) + Wolverine implementation (Infrastructure.Core) using `IDbContextOutbox<TDbContext>` so publish + `SaveChanges` are one atomic transaction.
  - [ ] **Durable local queues** per module (`attendance`, `reporting`, `recordings`, `billing`, `audit`), inbox dedupe enabled, retry policy (exponential backoff + jitter), dead-letter queue + admin replay endpoint/Wolverine CLI.
  - [ ] Tenant propagation: outgoing middleware stamps `TenantId`/`CorrelationId`/`UserId` headers; incoming middleware restores `ITenantContext` and RLS context.
  - [ ] Integration-event contracts live only in each module's `*.Contracts` project (versioned, additive-only).
  - [ ] **Inbox for external webhooks** (LiveKit, Stripe, Google): persist raw event id first, process via Wolverine handler → idempotent, out-of-order tolerant.
  - [ ] Metrics: outbox/inbox depth, DLQ count, handler latency (OpenTelemetry), alert on stuck envelopes.
  - [ ] Custom-fallback tables (`outbox_messages`, `inbox_messages`) **designed but not built** unless the spike fails.
- [~] **API host skeleton**: global exception middleware → ProblemDetails, API versioning (`/api/v1`), correlation-id middleware, Serilog + OpenTelemetry, health checks (`/health/live`, `/health/ready`), CORS allow-list, response compression, Scalar at `/scalar` (dev/staging only), security headers (HSTS, CSP, X-Content-Type-Options). *(done except OpenTelemetry)*
- [x] `ICurrentUser`, `ITenantContext`, `IClock`, `IDateTimeZoneProvider` (NodaTime for schedule maths).
- [ ] 🆕 **Hangfire platform setup** (was only described, never scheduled): `Hangfire.PostgreSql` storage in schema `hangfire`, **queues** `critical, default, reports, notifications, recordings, billing, maintenance`, `TenantJobFilter` (restore tenant context + RLS), global retry policy, dashboard behind admin auth + IP allow-list, **separate `Cirvo.Worker` host**, job-failure metrics/alerts.
- [ ] 🆕 **Redis platform setup:** connection multiplexer, key conventions `t:{tenantId}:…`, **Redis Streams** for heartbeats/attendance signals with consumer groups, presence hash, rate-limit counters, SignalR backplane.
- [ ] 🆕 **Error catalogue & localization infrastructure:** stable `error.code` list (e.g. `auth.invalid_credentials`, `org.pending_approval`, `link.invalid`), localized messages (Arabic/English) resolved from `Accept-Language`/user preference, ProblemDetails extensions (`code`, `traceId`).
- [ ] 🆕 **Feature flags** (`Microsoft.FeatureManagement`): `messaging`, `two_factor`, `billing_gateway`, `google_calendar`, per-tenant overrides.
- [ ] 🆕 **Seed & demo data** (also used by tests/NBomber): sample organization *Masar Bootcamp* (teams Frontend/Backend/UI/UX, mentors, students, rooms Reception/Studio A/Focus room/Lounge/Mentor desks/Guest booth, weekly schedules Sat–Fri, grace 10, heartbeat 30 s, min attendance 80 %, Drive-connected with sample recordings in every upload state) — so dashboards can be built against the exact numbers in the design.
- [ ] 🆕 **API conventions doc:** pagination (cursor), filtering/sorting syntax, `Idempotency-Key`, ETag/If-Match, date/time rules (UTC in API, org-TZ rendering by client), money in minor units + ISO currency, phone always E.164.
- [~] **RLS plumbing (spike + integration tests with Testcontainers/PgBouncer):** create `cirvo_app` (no owner/BYPASSRLS) and owner roles; migration helper that adds `ENABLE` + `FORCE ROW LEVEL SECURITY` and the `tenant_id = current_setting('app.tenant_id')::uuid` policy to every `ITenantScoped` table; `DbTransactionInterceptor` issuing `set_config('app.tenant_id', @id, true)` at transaction start; fail-closed behaviour (no tenant set ⇒ zero rows). No official EF Core guidance exists for this, so it is validated by tests, not assumed. *(Now covered by `RowLevelSecurityTests` against a real PostgreSQL 17 via Testcontainers: forced RLS + policy + org FK on every tenant table, fail-closed, cross-tenant write/reference rejected, immutable audit log. The same checks were also run by hand through PgBouncer in transaction mode. Remaining: automated concurrent A/B run through PgBouncer under load.)*
- [x] Architecture tests + sample vertical slice ("ping" command/query) proving the pipeline. *(arch tests + slice written; slice not yet run end-to-end — needs the outbox)*

**Exit criteria:** A sample command goes Controller → pipeline → handler → repository → outbox → event handler under test; architecture tests enforce layering.

---

### Phase 2 — Identity & Authentication (Weeks 3–4) 🔴 *(SRS §4.1, §4.2, App. A #3)*

Entities: `User`, `Credential`, `RefreshToken/Session`, `OtpChallenge`, `LoginAttempt`, `Device`.

Tasks
- [ ] Phone normalization/validation with **libphonenumber-csharp** (E.164); uniqueness per chosen account model.
- [ ] Password hashing **Argon2id** (`Konscious.Security.Cryptography` or `Isopoh`), tuned params, pepper from secret store, password policy + breached-password check (HIBP k-anonymity optional). 🆕 **Policy decision needed:** Security page says **12+ characters**, reset screen says 8 → implement as configurable `PasswordPolicy` (default **min 12**) validated on register, reset **and admin-created accounts**.
- [ ] `POST /auth/login` (phone+password): **generic error**, no org/phone enumeration (SRS §4.1), constant-time compare, dummy-hash on unknown phone.
- [ ] JWT access token (5–15 min) + **rotating refresh token** (hashed at rest, family tracking, reuse detection → revoke family); httpOnly secure SameSite cookie option for web.
- [ ] Sessions: list own sessions, logout, logout-all, **revocation** (token `jti`/session id checked via Redis denylist/session store).
- [ ] **Forgot password** flow: `POST /auth/password/forgot` (always 202) → OTP (🆕 **6 digits** — design shows 4, wireframe 6; hashed, **TTL 5 min**, single-use, max 5 attempts, **resend cooldown ~30–60 s** shown as "Resend in 24s") → `POST /auth/password/verify-otp` → `POST /auth/password/reset` → revoke other sessions + notify owner (SRS §4.2).
- [ ] `ISmsSender` abstraction + Twilio adapter + `FakeSmsSender` for dev; delivery log; cost counters per tenant.
- [ ] Brute-force/lockout: progressive delay, per-phone + per-IP + per-device limits (Redis sliding window), CAPTCHA hook (Turnstile) after N failures.
- [ ] MFA-ready design (TOTP table & interface, not implemented — "optional MFA later").
- [ ] Phone verification flow on registration/invite acceptance (`verified_at`).
- [ ] Audit events: login success/fail, password reset, session revoked.
- [ ] 🆕 **Login result states:** unknown phone / wrong password ⇒ **one generic error**; **only after phone+password are verified** may the API return an *organization-status notice* — `OrganizationPending` ("{Company} is still waiting for admin approval") or `OrganizationRejected` ("…registration wasn't approved…") — so the pending/rejected screens never leak whether a phone or company exists (Security page promise + SRS §4.1).
- [ ] 🆕 **Accounts are created by admins, not self-registered:** user is created in `Invited` state by an invitation (SMS), activated by accepting the invite and setting a password.
- [ ] 🆕 **Admin "Revoke sessions"** (`POST /members/{id}/revoke-sessions` with required reason, audited: *"revoked Ziad Morsy's sessions on all devices — Reason: phone changed"*) + **revoke all sessions on password change/reset** (Security page promise).
- [ ] 🆕 Rate limits keyed **per phone number and per device** (Security page: "Attempt limits per number and per device").
- [ ] 🆕 Per-organization **session timeout** (global setting, wireframe default 30 min idle) enforced on refresh.
- [ ] 🆕 **Phone-number change flow** (the audit log shows "Reason: phone changed" and admins revoke sessions): self-service change = OTP to **new** number + current password; admin-initiated change = reason required, old sessions revoked, member notified at the old number; uniqueness re-checked; audited.
- [ ] 🆕 **SMS abuse & cost protection:** per-number, per-device, per-IP and **global** OTP send limits, resend cooldown, daily cap per number, destination-country allow-list (anti SMS-pumping), provider fallback, cost dashboard per tenant, circuit breaker when provider fails (login by password keeps working).
- [ ] 🆕 **Terms/Privacy acceptance record:** store `terms_version`, `privacy_version`, timestamp, IP on registration and on invitation acceptance; re-acceptance flow when versions change.
- [ ] 🆕 **Password lifecycle for admin-created accounts:** invited user sets own password via SMS link (no admin ever sees or sets it); optional admin-triggered "send reset code".

Tests: unregistered phone cannot log in (SRS §13.2); OTP expiry/single-use/reuse; refresh-token reuse detection; rate-limit tests; timing-equalization test.

**Exit criteria:** Security + authorization tests pass (SRS §14 Sprint 2).

---

### Phase 3 — Tenancy, Organizations, Memberships & RBAC (Weeks 4–5) 🔴 *(SRS §3, App. A #2)*

Entities: `Organization`, `OrganizationMember`, `Role`, `Permission`, `RolePermission`, `Team`, `TeamMember`, `Invitation`.

Tasks
- [ ] Organization aggregate (name, timezone IANA, language, week start, settings JSONB, status per §6.3). 🆕 Organizations are **no longer created directly by public sign-up**: the *create organization + first admin* command is an **internal provisioning command invoked by approval in Phase 3b** (platform-admin can also create one manually). Teams/Invitations below are the *domain model*; the bulk-invite UX and approval workflow live in Phase 3b.
- [ ] 🆕 **Permission catalogue & role matrix** implemented exactly as §6.2 (seeded, versioned, covered by the authorization-matrix test).
- [ ] **Tenant resolution pipeline** (§4) + RLS + query filters + interceptor; `TenantIsolation` test harness created now and extended every phase.
- [ ] Roles: `PlatformSuperAdmin`, `OrganizationAdmin`, `SeniorMentor`, `Student/Member`, `Guest` (SRS §3) → **permission-based** (`attendance.adjust`, `schedule.manage`, `reports.view.all`, `recording.view`, …); custom roles per org (later).
- [ ] `PermissionAuthorizationHandler` + `[HasPermission("...")]` attribute; resource-based checks (own record vs others).
- [ ] Memberships: invite, accept, suspend, remove; multi-org users (org switch → new token).
- [ ] **Invitations**: signed single-use token (hash at rest, TTL, bound to phone/user/org) (SRS §4.3, §12).
- [ ] Teams (needed for team-level reports, SRS §2.4, §6.1).
- [ ] Platform admin API: list orgs, suspend org, impersonation-free support access with **mandatory justification** + audit (SRS §3 restrictions).
- [ ] Audit module (append-only): `audit_logs` (actor, action, target, ts, before/after JSON, ip, correlation id), DB role without UPDATE/DELETE grants, partitioned monthly. Hook via domain events + `[Audited]` command attribute.

**Exit criteria:** User from Org A cannot read Org B data even with guessed IDs on every endpoint (automated); role changes audited.

---

### Phase 3b 🆕 — Company Registration, Platform Approval, Teams & Bulk Invitations (Weeks 5–6) 🔴 *(Figma audit §3.1–3.2, §3.17)*

> Not in the SRS. The design makes **organization creation a request that a platform admin approves**; nothing else can start until it exists.

Entities: `CompanyRegistrationRequest` (company_name, applicant_name, phone, password_hash, **student_count_band** e.g. "21–50", terms_accepted_at/version, status `Pending|Approved|Rejected`, rejection_reason, reviewed_by, reviewed_at), `OrganizationStatus` (`PendingApproval|Active|Rejected|Suspended|Trial`), `Team/Cohort`, `MentorAssignment` (team ↔ mentor), `Invitation` (bulk batch id).

Tasks
- [ ] `POST /public/company-registrations` (anonymous, rate-limited, CAPTCHA): validates phone (E.164), **password policy**, terms accepted; creates the request **and a dormant applicant user + organization in `PendingApproval`** (or only the request — decide); returns a neutral "request received" (the missing `authentication 3` screen).
- [ ] **Super-admin review queue** API: list/filter, view details, **Approve** (provisions organization, first **Organization Admin**, default policies, **Starter plan or 14-day trial**, default workspace + rooms) / **Reject with reason**; SMS/email notification to applicant; everything audited.
- [ ] Login integration (Phase 2): pending/rejected notices after credential verification only.
- [ ] **Teams / cohorts** CRUD (Frontend, Backend, UI/UX…) + **mentor assignment** (a student belongs to one cohort with a mentor); reports and dashboards group by team.
- [ ] **Bulk SMS invitations:** `POST /members/invitations` accepts *phone numbers, one per line*, **team**, **role**, validates/normalizes, dedupes, returns per-row result; invitation states `Pending → Accepted | Expired | Revoked`, **Resend**, listed under *Pending invites*; SMS text includes org name ("join Masar Bootcamp").
- [ ] **Student/member import** (CSV/paste) with a dry-run preview (**inferred** need for 20–200-student cohorts).
- [ ] Membership states `Active | InvitePending | Suspended`; `Revoke sessions` hook (Phase 2).
- [ ] **Super Admin console APIs** (wireframes 09–11): platform KPIs (organizations, active users, live sessions, system health), organization list (plan, members, created, status; filters), suspend/reactivate, **global settings** (default language, **recording retention default 90 d**, **session timeout 30 min**), **system status tiles** (API, Media servers, Recording upload, Storage — fed by health checks).
- [ ] Tests: unapproved org cannot create content; rejected org cannot sign in as admin; applicant cannot approve own request; cross-tenant isolation for the review queue (platform scope only).

**Exit criteria:** end-to-end — register → super-admin approves → admin signs in → bulk-invites students → student accepts SMS invite and signs in; all steps audited and isolation-tested.

---

### Phase 4 — Workspaces, Rooms, Maps & Access Links (Weeks 6–7) *(SRS §4.3–4.4, §7, App. A #4)*

Entities: `Workspace`, `Room`, `MapDefinition` (tiles/objects/collision JSON + version), `AccessLink`, `AccessLinkUsage`, `GuestIdentity`, `WorkspaceMember`.

Tasks
- [ ] Workspace/Room CRUD; room type (public/private/meeting/focus), privacy, capacity, boundaries (polygons) (FR-VO-01, FR-VO-04).
- [ ] Map storage with **versioning** + JSON schema validation; asset references (S3 pre-signed upload for tilesets).
- [ ] **Access links** (4 types — SRS §4.3): `PrivateWorkspace`, `PublicGuest`, `MemberInvitation`, `PasswordlessAccess`.
  - Token = 256-bit random, **only SHA-256 hash stored**, never logged (SRS §12).
  - Config: public/private, guest toggle, expiry, participant cap, target org/workspace/room, allowed mic/camera/screen/chat, optional host approval, revoke (SRS §4.4).
  - Passwordless: short-lived (≤ 15 min), single-use, bound to user+org+workspace+intended use; consumed atomically (`UPDATE … WHERE used_at IS NULL`).
  - **Guests get a separate identity** and a restricted permission set; can never carry student/mentor privileges (SRS §4.4).
  - Private link only *locates* workspace; authentication + membership still enforced (SRS §13.2).
- [ ] Guest approval queue (host approves via real-time notification).
- [ ] 🆕 **Room access model** (Admin → Rooms): visibility `Public | MembersOnly | PrivateInviteOnly`, flag `GuestsAllowed`, per-room capabilities `Microphone | Camera | ScreenShare | RecordingAllowed`; **"N inside"** live counts + avatar stack (from presence); **New room** (name + privacy, *drawn on the map afterwards*); **Access rules** edit; effective permission = org policy ∩ room rules ∩ role ∩ link scope (server-enforced).
- [ ] 🆕 **Access-link creation** also available **inside the virtual office**: fields **type, target room, expiry, participant cap, host approval, mic / camera / screen share / chat**; link table shows **Uses (x / cap)** and statuses **Active · Used · Expired · Revoked** (passwordless becomes *Used* after one redemption); KPIs *Active links · Guests this month · Revoked links*; copy/revoke actions.
- [ ] 🆕 **Organization guest policy:** *Approval for guests* (Required/Optional) and *Default role*; precedence rule — org policy is the floor, a link may only be stricter.
- [ ] 🆕 **Guest-minute metering** (guest session duration per org per month → Billing "Guest minutes 1,240 / 5,000").
- [ ] 🆕 **Wireframe-only guest/invite pages' contracts:** `GET /access/links/{token}` returns *valid / invalid-expired-revoked* (single neutral "This link can't be used" payload), invitation acceptance (name, phone, password → create account & join), guest join request → "Waiting for the host…" state.
- [ ] Access audit trail for every link use/revocation.
- [ ] Cleanup job: expire links (Hangfire recurring).

**Exit criteria:** SRS §13.2 access-control scenarios green (guest link = guest permissions only; revoked/expired token unusable; private link no bypass).

---

### Phase 5 — Scheduling Engine (Weeks 7–8) 🔴 *(SRS §5.1, App. A #5)*

Entities: `ScheduleRule` (versioned), `ScheduleRuleVersion`, `ScheduledSession` (materialized), `Holiday`, `Leave/ApprovedAbsence`, `ScheduleException`, `ExtraSession`, `PolicyProfile` (grace, min attendance %, break rules, verification window).

Tasks
- [ ] Recurring weekly rules (days, start/end local time, IANA timezone, grace period, min expected attendance, breaks) + one-off sessions + extra sessions.
- [ ] **Session generator** (Hangfire recurring + on-change): materializes `ScheduledSession` rows N days ahead with **UTC start/end + policy snapshot** (SRS §9 "policy snapshot"; SRS §5.1 history preserves old policy).
- [ ] DST-safe evaluation with **NodaTime** (test spring-forward/fall-back, SRS §15).
- [ ] Holidays (org/team calendars), approved absences/leave → generate *Excused* expectation.
- [ ] Future schedule changes (effective-from versioning); never rewrite past sessions.
- [ ] Change tracking: who/when/what (audit), "schedule never marks attendance" invariant (SRS §5.1, §13.1).
- [ ] Queries: my schedule, member schedule, team calendar, conflicts detection.
- [ ] Optional Google Calendar sync interface (P1 placeholder).
- [ ] 🆕 **Schedule kinds:** cohort session, **office hours (optional — decide whether it counts toward attendance %)**, project review, extra session, public holiday; each block carries **its own grace period** (default from org policy = 10 min).
- [ ] 🆕 **Week start day** is an organization setting (**Saturday** in the design: Sat–Fri); calendar endpoints return week boundaries in the org time zone.
- [ ] 🆕 **"New schedule" command** fields: members **or team**, days (chips), start/end, timezone, grace, "repeats every week until you change it"; *Everyone / Mentors / Students* filter on queries; *My schedule* (member) with **notification on change** (domain event → notifications service).
- [ ] 🆕 Schedule-change **audit entries with before/after** (e.g. `18:00–22:00 → 17:30–21:30`) and "changes apply forward; past reports keep their original policy" enforced via policy snapshot on each materialized session.

**Exit criteria:** Boundary cases (midnight crossing, DST, timezone change) tested; historic sessions immutable.

---

### Phase 6 — Attendance Engine 🔴🔴 (Weeks 8–10) *(SRS §5.2–5.4, App. A #6)*

Entities: `AttendanceEvent` (append-only), `AttendanceSession` (per member per scheduled session), `HeartbeatPolicy`, `AttendanceAdjustment`, `BreakInterval`, `ConnectionSession`.

Event types: `Scheduled`, `Joined`, `Heartbeat`, `Disconnected`, `Reconnected`, `Left`, `BreakStarted`, `BreakEnded`, `ManualAdjustment`.

Tasks
- [ ] **Event ingestion** (idempotent): `POST /attendance/events` (from World Server / API) with `event_id` dedupe key; **server timestamp is the source of truth** — client timestamps only advisory (SRS App. B).
- [ ] High-throughput heartbeat path: World Server writes heartbeats to **Redis stream**; a Hangfire/BackgroundService batch consumer folds them into interval records (don't insert a row per heartbeat into the hot table).
- [ ] Pure, deterministic **`AttendanceCalculator` domain service** (no I/O) producing:
  - raw lateness = `max(0, first_verified_join − scheduled_start)`
  - counted lateness = `max(0, raw − grace)` (SRS §5.3)
  - statuses: `OnTime`, `Late`, `Absent`, `PartialAttendance`, `Excused`, `PendingReview`
  - confirmed connected time (interval merge, no double-count on reconnect), disconnected time, break time, idle time (reported separately), audio/video participation time (separate metric) (SRS §5.4)
  - Absent only finalized after session end + verification window (job: `FinalizeAttendanceJob`).
- [ ] Multi-tab / multi-device policy: single active connection per user per workspace (newest wins or reject — configurable), overlapping intervals merged.
- [ ] **Manual adjustments**: permission `attendance.adjust`, mandatory reason, before/after snapshot, audited, original events never deleted (SRS §5.1, §13.1). Students/mentors cannot alter own history.
- [ ] Recalculation job (idempotent) when policy/adjustment changes.
- [ ] Immutable/append-only event table (revoke UPDATE/DELETE, partition by month; retention policy job).
- [ ] Labels: expose metrics as "connected time" — never "worked time" (SRS §5.4, App. B).
- [ ] 🆕 **`AttendancePolicy` (versioned per org, snapshotted per session):** `timezone`, `grace_minutes` (10), **`heartbeat_seconds` (30)**, **`min_attendance_pct` (80)**, **`verification_window_minutes`** (*length not specified in design — only "window ends 10:30 PM" for a 10 PM session*), **`disconnect_grace_seconds`** (design: "attendance keeps counting for a short time" after connection loss — define, e.g. 2–3 missed heartbeats), `track_idle`, `allow_breaks`, `lateness_alerts_for_mentors`.
- [ ] 🆕 **Correction requests:** `CorrectionRequest` (requester mentor/student, session, current status, requested status, **reason**, state `Pending|Approved|Rejected`, reviewer); mentor = *Request edit*, student = *Request review* ("Review request sent" badge); admin queue + **Adjust** modal (new status + required reason + "saved in the audit log with your name and time"); approving writes an `AttendanceAdjustment`; counts feed the **Pending review** KPI and the nav badge.
- [ ] 🆕 **Student standing** derived from attendance %: `OnTrack | Watching | BelowMinimum | UnderReview` (min 80 %) — drives mentor "Students needing follow-up" and the admin *Below minimum* KPI.
- [ ] 🆕 **Breaks:** `BreakStarted/Ended` accepted only when policy `allow_breaks`; break time excluded from connected time and reported separately.
- [ ] 🆕 **Left-early detection** (departure before session end → `Partial`, "Left 1h 40m early") and **left-early count** in reports.
- [ ] 🆕 **Statuses are provisional until finalization:** UI shows live status but "final only after each session and its verification window end"; expose `is_final` and `finalizes_at`.
- [ ] Property-based tests (FsCheck) on the calculator: reconnect never double-counts, sum of intervals ≤ session window, etc.

Acceptance tests (from SRS §13.1): 6:00 start + 10 min grace → 6:07 = On Time/0 counted; 6:15 = Late/5 min; reconnect no double count; schedule alone ≠ present; correction needs reason + audit.

**Exit criteria:** Boundary + reconnect behaviour tested (SRS §14 Sprint 3).

---

### Phase 7 — Reporting, Dashboard, Exports & Notifications (Weeks 10–11) *(SRS §6, App. A #7)*

Tasks
- [ ] **Read models** (CQRS query side): `daily_attendance_summary`, `member_period_summary` (materialized/rollup tables refreshed by jobs + event handlers) → fast dashboards without scanning events.
- [ ] Admin dashboard queries: expected today, present/late/absent/excused/pending counts, total connected time, punctuality rate, team comparisons, incomplete sessions, repeated disconnects, exceptions needing review; filters (date, team, role, member, status, workspace).
- [ ] Member/mentor reports: scheduled vs attended, punctuality %, avg counted lateness, scheduled vs connected time, early departures, trends (weekly/monthly), session detail. Role-scoped visibility (own vs managed) — enforced server-side.
- [ ] **CSV export** (streaming, `IAsyncEnumerable`, large exports as Hangfire job → blob → signed download link, expiring); XLSX via ClosedXML (optional); respect timezone + data minimization (SRS §6.3).
- [ ] **Notifications**: daily/weekly summary emails (recurring Hangfire jobs per org timezone), lateness/absence alerts, configurable recipients & schedule, **delivery logs**.
- [ ] Report reconciliation tests with fixtures (SRS §14 Sprint 4 exit: "reports reconcile").
- [ ] Caching of dashboard queries (HybridCache, tenant-keyed, short TTL + event invalidation).
- [ ] 🆕 **Role dashboards (exact KPIs from the design):**
  - *Admin overview:* present now (of expected), on-time (+trend %), late, absent ("final after window"), pending review; attendance-by-date (Today/Yesterday/date) with late/absent members **and their mobile numbers**; punctuality last 14 days; **Needs your review** queue; **Live in the office now** (room + state); **Teams compared** (punctuality % per team).
  - *Admin → Students:* total students, avg attendance (+ delta, min 80 %), below-minimum count, late arrivals this week (Δ vs last week); per-student drawer (joined date, last seen, attendance %, connected hours, last-4-weeks bars), **Open student report**, **Send message**.
  - *Mentor home:* students present now (x of N), late today (after grace), own attendance this month (min 80 %), this week's recordings; **Students needing follow-up** (repeat lateness, below minimum, review requested); *My sessions* (This week / Next week / Past) with attended x of y.
  - *Student home:* attendance rate (vs 80 % minimum), times late, connected hours of scheduled hours, sessions left this week; *My attendance* calendar (month) + recent sessions + review request state.
- [ ] 🆕 **CSV export spec:** columns `member, team, scheduled_start, first_join, counted_lateness_min, connected_min, disconnects, status` with status ∈ `ontime|late|pending|excused|absent|partial`; "respects your role and timezone"; mentors export only their cohort.
- [ ] 🆕 **Email schedule:** `ReportSchedule` (frequency daily/weekly/monthly, send time 8:00 AM org TZ, recipients list) + **daily email summary** setting; **lateness alerts for mentors**.
- [ ] 🆕 **Reports table metrics:** sessions attended x/y, punctuality %, avg lateness min, connected/scheduled hours, left-early count; ranges Daily/Weekly/Monthly.
- [ ] 🆕 **Notification service** (see Phase 12b) consumed here: in-app bell, SMS, email with delivery log.

---

### Phase 8 — World Server & Real-Time (Weeks 10–13) 🔴 *(SRS §7, §10, §11, App. A #8)*

(Design details in §10.)

Tasks
- [ ] `Cirvo.WorldServer` host: SignalR hub (`/hubs/world`), JWT auth (WebSocket query-string token), tenant/workspace group scoping.
- [ ] **Authoritative movement**: client sends *input intent* (direction/target); server validates speed, collision map, room boundaries, restricted rooms, teleport/spoof detection; broadcasts snapshots (10–20 Hz tick, delta-compressed, MessagePack). (SRS §7, §13.4.)
- [ ] Presence service (Redis): states from the design — `Online | Away | Offline | InMeeting | InConversation | Available` per workspace/room; **presence ≠ attendance status** (SRS §7). 🆕 Exposed to the API as a **read-only Redis presence view** (admin "Live in the office now", member list "Online · 14", room "N inside" counts) — the API never writes presence.
- [ ] Room membership & access enforcement on join/move; proximity computation (spatial hash grid) → emit `ProximityChanged` events to clients for audio mixing.
- [ ] Avatar state (position, direction, appearance id), online member list (FR-VO-06).
- [ ] Emits attendance signals (`Joined`, `Heartbeat`, `Disconnected`, `Left`) to Phase 6 pipeline via Redis stream.
- [ ] Horizontal scale: **Redis backplane**, **sharding by workspace** (consistent hashing; one authoritative "world instance" owns a workspace; sticky routing), graceful shard handoff.
- [ ] Map hot-reload on admin change, soft limits per room/workspace by plan.
- [ ] Chat in-world (basic, rate-limited) hooks for P1.
- [ ] 🆕 **World coordinate model:** the design shows an **isometric/rotatable, zoomable** floor (WASD or click-to-move, drag to rotate, scroll to zoom, *Reset view*) → authority works on a **2D logical grid** (x,y,facing); rotation/zoom are **client-only camera concerns** and must not affect server validation. Document the grid size, speed limits and collision format in the map schema.
- [ ] 🆕 **Room rules sync (API → World Server):** World Server caches room visibility/guest/capability flags and org guest policy; invalidated by integration events `RoomRulesChanged`, `MapPublished`, `MembershipChanged`, `AccessLinkRevoked`; on cache miss it asks the API (service-to-service token). Denials return `AccessDenied(roomId, reason)` → client shows *"You can't enter Room C — invite-only"*.
- [ ] 🆕 **Reconnect semantics:** on socket drop the server keeps the avatar/attendance "alive" for `disconnect_grace_seconds` ("Your attendance keeps counting for a short time"); after that emits `Disconnected`; `Reconnect` resumes with a resume token without double counting.
- [ ] 🆕 **Guest flow in real time:** guest join request → host sees approval prompt → `GuestApproved/Denied` → guest enters *Waiting for the host…* state; guests get a restricted hub scope and are excluded from attendance, included in **guest-minute metering**.
- [ ] 🆕 **Create-link and invite actions inside the world** call the Phase 4 APIs (no duplicate logic in the hub); *Invite* produces a member-invitation or guest link per the actor's permission.
- [ ] **NBomber WebSocket scenarios** (join/move/snapshot, reconnect storm, 6:00 PM spike) + soak run to set the first published concurrency target (SRS §11, App. B) — see §11.1.
- [ ] Real-time **security & isolation tests** (§11.2/§11.3): token required, crafted `Move` rejected, cross-tenant group join rejected, message-flood throttling.

**Exit criteria:** Multiple clients see consistent state; crafted requests cannot enter restricted rooms or leave bounds (SRS §13.4).

---

### Phase 9 — Media Integration (LiveKit) (Weeks 13–14) *(SRS §7 FR-VO-04/05/07, App. A #9)*

Tasks
- [ ] `IMediaProvider` abstraction + LiveKit adapter.
- [ ] `POST /media/token`: issues **short-lived, scoped** LiveKit JWT (room = `t:{tenant}:r:{room}`, permissions: canPublish audio/video/screen from room policy + role + link config).
- [ ] Proximity audio contract: World Server → client proximity list; server-side enforced track subscription permissions (LiveKit `UpdateParticipant`).
- [ ] **LiveKit webhooks** endpoint (signature verified, idempotent): participant joined/left, track published → feeds attendance *media participation* metric (audio/video time separate from connection time, SRS §5.4).
- [ ] Moderation: mute/remove participant, camera/mic/screen permission toggles (FR-VO-07), host controls, kick/ban.
- [ ] Meeting rooms (scheduled meetings tied to `ScheduledSession`).
- [ ] Media cost counters per tenant (participant-minutes) → Billing metering (SRS §15).

---

### Phase 10 — Recording Pipeline & Google Drive Integration 🔴 (Weeks 14–15) *(SRS §8, App. A #10)*

**Recording topology (ADR-005):** LiveKit **Egress** → temp S3/Blob → Hangfire upload job → Drive.

Entities: `Recording`, `RecordingConsent`, `DriveConnection` (encrypted creds), `UploadAttempt`.

Tasks
- [ ] Recording lifecycle: `RecordingStarted` (host-only permission; visible notice broadcast to room; **consent captured per participant** and stored) → Egress → `RecordingFinalized` webhook → `Pending`.
- [ ] **Drive OAuth 2.0**: auth-code + PKCE, `state` anti-CSRF bound to org+user, minimal scope (`drive.file`), callback, store refresh token encrypted (ASP.NET Data Protection w/ key-ring in KMS/Blob, or envelope encryption with KMS), states `Connected / Expired / Error`, disconnect + revoke at Google, re-authorize flow (SRS §8.1).
- [ ] Folder selection/creation; structure `Virtual Office Recordings / Org / Year / Month / Team / session` (SRS §8.3), file name uses stable session id, no sensitive PII.
- [ ] **Upload job** (`UploadRecordingToDriveJob`): Hangfire queue `recordings`, `[AutomaticRetry(Attempts=0)]` + own state machine → `Pending → Uploading → Uploaded | Retrying → Failed`; **resumable upload session URI persisted** so retries resume; exponential backoff + jitter; idempotency key = recording id (+ Drive `appProperties` lookup before create) → **no duplicate files** (SRS §8.4).
- [ ] Failure handling: revoked grant → mark connection `Expired`, alert admins; quota exceeded; permission errors; network → retry; `Failed` → admin alert + **safe manual retry** endpoint.
- [ ] Persist Drive file id, URL, size, duration, session id, upload state, timestamps (SRS §8.2.5). Links **never public** by default.
- [ ] Authorized-viewer access (`recording.view`) + **access log**; stream via short-lived signed URL / Drive permission check.
- [ ] Retention/deletion job per plan policy, deletion of Drive + temp files, temp cleanup after success (SRS §8.4).
- [ ] Polly resilience pipeline on Google HttpClient; circuit breaker; quota-aware throttling.
- [ ] Failure-mode tests with WireMock (429, 403 quotaExceeded, 401 revoked, network drop mid-upload, duplicate-trigger).
- [ ] 🆕 **Upload state model to match the UI:** `Queued/Pending → Uploading (progress %) → Uploaded | Retrying (attempt n of **5**, next retry in N s) → Failed (reason code + human message, e.g. "Drive storage is full. Free up space, then retry.")`; `max_attempts = 5` configurable, backoff schedule documented; **unify "Queued" and "Pending"** into one enum.
- [ ] 🆕 **Disconnect Drive** behavior: new recordings stay `Pending` until reconnect; files already in Drive remain; **Change folder** and **Keep connected / Disconnect** confirmation; connection card shows account email → folder path (`Cirvo Recordings / {Org} / {Year} / {Month}`); decide whether `/Team/Session` levels are used.
- [ ] 🆕 **Consent:** org setting *Recording consent notice*; participants get the dialog **"This session will be recorded… I agree to be recorded"** (Leave session / I agree); persist `RecordingConsent` per participant; recording allowed only when org policy **and** room flag *Recording allowed* **and** host permission all pass; mentors can record only *"when your organization allows it"*.
- [ ] 🆕 **Viewer rules:** students see recordings of **their own cohort's sessions**; mentors see sessions they host/attend; admins see all; "New recordings" and "This week's recordings (uploaded to Drive)" counters on dashboards; **Open in Drive** returns a permission-checked link (never public).
- [ ] 🆕 Recording-storage metering (GB) → Billing usage meter (38 / 100 GB).

**Exit criteria:** SRS §13.3 scenarios + retry/quota/revocation/duplicate tests pass (SRS §14 Sprint 7).

---

### Phase 11 — Billing, Plans & Entitlements (Weeks 15–16; **entitlements/trial/usage in the pilot, payment gateway after** — see §6.1) *(SRS §10.2, §2.2 later scope)*

Entities: `Plan`, `PlanFeature`, `Subscription`, `Invoice`, `UsageRecord`, `Entitlement`, `PaymentEvent`.

Tasks
- [ ] `IBillingProvider` (Stripe adapter first; provider selection pending SRS §16).
- [ ] Plans: seats, workspaces, recording storage, participant-minutes, feature flags.
- [ ] Subscription lifecycle: trial, upgrade, downgrade, failed payment, cancellation, **grace period** (state machine).
- [ ] **Webhooks**: signature verification, **idempotent** processing via the Wolverine inbox (dedupe on provider event id), out-of-order tolerant.
- [ ] **Entitlement service** (`IEntitlementService.Can(...)`, `GetLimit(...)`) used by handlers (e.g. block creating a workspace over limit) — cached per tenant.
- [ ] Usage metering jobs (storage GB, participant-minutes, seats) → Stripe usage records.
- [ ] Customer portal link endpoint; invoice history.
- [ ] Dunning emails, suspension behaviour (read-only mode instead of data loss).
- [ ] 🆕 **Plan catalogue from the design** (Pricing page; fill the "Not listed" cells first): 

  | Entitlement | Starter ($0/seat) | Academy ($8/seat) | Institution ($14/seat) |
  |---|---|---|---|
  | `max_members` | 15 | unlimited *(but Billing shows seat cap 60 — decide)* | unlimited |
  | `max_workspaces` / `max_rooms` | 1 / 4 | 5 / unlimited | 5 / unlimited |
  | `report_granularity` | daily | weekly + monthly | weekly + monthly |
  | `csv_export` | yes | *not listed* | *not listed* |
  | `drive_recordings` | no | yes | yes |
  | `guest_links` | *not listed* | yes | yes |
  | `custom_retention` / `advanced_analytics` / `dedicated_support` | no | no | yes |

  Billing intervals **monthly / yearly (2 months free)**; **14-day trial, no card**; trial countdown ("9 days left. Then $8 per seat per month"); **Add payment method**, **Compare plans**, **Talks to sales** (Institution → creates a sales lead); invoices (Month · Plan · Amount · Status `Trial|Paid`) with **PDF** download.
- [ ] 🆕 **Usage meters shown to admins:** **Seats** (46 / 60), **Spaces** (2 / 5), **Recording storage** (38 / 100 GB), **Guest minutes** (1,240 / 5,000) — decide behavior at 100 % (block, warn, overage); expose `GET /billing/usage`.
- [ ] 🆕 **Plan-change effects:** downgrade below current members/rooms/workspaces ⇒ read-only/archive rules (not data deletion); Starter lacks Drive recordings ⇒ recordings stay `Pending` and the Drive card shows an upgrade prompt.

---

### Phase 12 — P1 Features (Weeks 15+, parallelizable) *(SRS §2.3, FR-VO-08..10)*

- [ ] Messaging: DMs & channels (SignalR + Postgres, per-tenant, retention, search later).
- [ ] Custom avatars, furniture, office themes (asset catalogue, per-plan).
- [ ] Google Calendar integration (OAuth, two-way sync of scheduled sessions via Hangfire).
- [ ] Advanced analytics & usage dashboards.
- [ ] Webhooks-out for customers (HMAC-signed, retries via the Wolverine outbox).
- [ ] P2: AI summaries & transcripts (LiveKit egress audio → STT → summarisation behind `IAiSummaryService`).

---

### Phase 12b 🆕 — Cross-cutting platform services required by the design (parallel with Phases 7–11)

- [ ] **Notifications service:** channels `InApp | Sms | Email`; templates per event (schedule changed, invitation, OTP, review request decided, upload failed, lateness alert, daily summary, trial ending); user preferences; **bell unread counts** (nav badges: Message 3, Attendance 4); delivery log + retries via Wolverine/Hangfire; per-tenant SMS cost counters.
- [ ] **Global search (⌘K)** across members, sessions, rooms, recordings — tenant-scoped, permission-filtered (Postgres FTS/`pg_trgm` first; external engine only if needed).
- [ ] **Localization:** Arabic **RTL** and English for emails/SMS/API messages; org default language (global setting) + user "Arabic interface" preference; error `code`s stable, messages localized; **week start day** and number/date formats per locale.
- [ ] **Public-website back-office:** `POST /public/contact` (name, organization, phone +country, email, team-size band, message → `ContactLead`, auto-reply "we reply within one business day", spam protection); *Talks to sales* leads from Pricing; **Help-center content** (categories with article counts, search, "most read") via a headless CMS or `HelpArticle` table — decide; Security **vulnerability report** inbox (`security@cirvo.app`, 48 h SLA — operational).
- [ ] **Messaging (P1 but already designed for all roles):** channels (`#general`, team channels, `Mentors`) + direct messages, unread counts, write/send — keep behind a feature flag; confirm MVP scope.
- [ ] **Presence vs attendance separation** contract: `Online | Away | Offline | In a meeting | In a conversation | Available` served from Redis presence, never written to attendance records.
- [ ] **Marketing-claim hygiene:** public stats (orgs, users, hours, uptime) must come from real metrics or be removed — expose an internal `/platform/stats` only when verifiable.

---

### Phase 13 — Hardening: Security, Performance, Reliability (Weeks 16–18) 🔴 *(SRS §14 Sprint 8)*

- [ ] **Security review**: OWASP ASVS L2 checklist, dependency audit, secret scan, pen-test (internal + external if budget), IDOR sweep on every endpoint family, SSRF review (Drive/LiveKit/webhook calls), mass-assignment review (DTOs only).
- [ ] **Performance campaign with NBomber** (§11.1): load, **stress** (find breaking point), **spike** (6:00 PM mass-join), **soak** (8–24 h leak hunt), **capacity** (1/2/4 pods), **noisy-neighbour** fairness; API p95, login burst, heartbeat ingestion, WS concurrency per world instance, report queries at 1M events, upload throughput. Produce documented capacity numbers + SLO thresholds (SRS §11) and wire thresholds into CI.
- [ ] **Security campaign** (§11.2): full security suite green, authorization-matrix coverage = 100 % of endpoints, ZAP full scan clean of High/Medium, external pen-test findings fixed, ASVS L2 sign-off.
- [ ] **Isolation campaign** (§11.3): isolation suite green incl. pooled-connection/PgBouncer concurrency and **mutation guard** (suite fails when filter/RLS is disabled); results attached to the pilot sign-off checklist.
- [ ] DB tuning: indexes review (`TenantId` leading column everywhere), `EXPLAIN` of top queries, partitioning of `attendance_events` & `audit_logs`, PgBouncer, read replica for reports.
- [ ] **Tenancy hardening:** re-run the pooled-connection leak test under PgBouncer at load; audit that no table lacks RLS/`FORCE` (CI query against `pg_class`/`pg_policies`); verify the app role has no `BYPASSRLS`/ownership; document the procedure to migrate a tenant from the pool to a dedicated database (silo tier).
- [ ] **Backups**: automated PITR, **tested restore drill**, retention policy, per-tenant export/erase tooling (GDPR-style export & deletion) (SRS §12).
- [ ] Chaos/failure tests: Redis down, DB failover, LiveKit outage, Google down, SMS provider down (graceful degradation + alerts).
- [ ] Runbooks: incident response, key rotation, restore, tenant offboarding, "recording stuck" playbook.
- [ ] Accessibility of API errors/messages; i18n-ready (Arabic/English) message catalog for emails/SMS.
- [ ] SLO definitions + alert rules (error rate, latency, job failures, queue depth, upload failures).

---

### Phase 14 — Production Launch & Pilot (Week 18+)

- [ ] IaC (Terraform) for prod: VPC, managed Postgres (HA + PITR), managed Redis, container platform (AKS/EKS/ECS), object storage, CDN, WAF.
- [ ] Blue/green or rolling deploys, EF migration strategy (**idempotent SQL bundles**, expand/contract, never auto-migrate on startup in prod).
- [ ] Feature flags (`Microsoft.FeatureManagement`) for staged rollout / per-tenant enablement.
- [ ] Pilot with 1–2 organizations, pilot checklist signed off (SRS §14), hypercare dashboards, feedback loop.
- [ ] Support tooling: tenant lookup, job retry UI (Hangfire dashboard), audit viewer.
- [ ] Public API docs (Scalar) + status page + changelog.

---

### 6.1 🆕 Release slicing — what the pilot contains vs. GA

| Capability | Pilot (week ~18) | GA / post-pilot | Notes |
|---|---|---|---|
| Company registration + platform approval, Super-Admin queue | ✅ | | Phase 3b |
| Phone/password auth, OTP reset, sessions, admin revoke | ✅ | | Phase 2 |
| Orgs, roles, teams, bulk SMS invitations, audit log | ✅ | custom roles | Phase 3/3b |
| Workspaces, rooms + access rules, access links (4 types), guest approval | ✅ | map editor polish | Phase 4 |
| Schedules (recurring/one-off/extra/holiday), policy snapshots | ✅ | Google Calendar sync | Phase 5 |
| Attendance engine, corrections + requests, finalization | ✅ | | Phase 6 |
| Dashboards (admin/mentor/student), reports, CSV, email schedules | ✅ | XLSX, advanced analytics | Phase 7 |
| World Server (movement, presence, proximity audio), media, screen share | ✅ | custom avatars/furniture | Phases 8–9 |
| Recording → Google Drive with retries, consent | ✅ | retention automation per plan | Phase 10 |
| Plans/entitlements/trial/usage meters (**manual invoicing**) | ✅ | **payment gateway, dunning, yearly billing, PDF invoices** | Phase 11 — SRS lists billing as later scope |
| Notifications (SMS + email + in-app), Arabic/English | ✅ | push notifications | Phase 12b |
| Global search (⌘K) | | ✅ | |
| Messaging (channels + DMs) | | ✅ (flag) | SRS P1, though drawn in the design |
| Two-step verification | | ✅ | design says "Soon" |
| AI summaries/transcripts | | ✅ (P2) | |
| Public-website back-office (contact leads, help center) | ✅ minimal | CMS | |

### 6.2 🆕 Permission matrix (seeded in Phase 3; enforced server-side; every row is covered by the authorization-matrix test)

Legend: ✅ all in own organization · **own** = own records only · **cohort** = students/sessions of the mentor's own team(s) · — = denied · 🔒 platform scope, reason-required & audited.

| Permission | Super Admin | Org Admin | Mentor | Student | Guest |
|---|---|---|---|---|---|
| `platform.registrations.review` / `platform.orgs.manage` / `platform.settings.manage` / `platform.health.view` | ✅ | — | — | — | — |
| `platform.customer_data.access` (support) | 🔒 | — | — | — | — |
| `org.settings.manage` (preferences, attendance policy, guest policy, language) | — | ✅ | — | — | — |
| `org.billing.manage` / `billing.view` | — | ✅ | — | — | — |
| `audit.view` | — | ✅ | — | — | — |
| `members.view` | — | ✅ | cohort | — | — |
| `members.invite` / `members.manage` (role, suspend, remove) / `members.revoke_sessions` | — | ✅ | — | — | — |
| `teams.manage` / `mentor_assignment.manage` | — | ✅ | — | — | — |
| `rooms.manage` / `maps.manage` | — | ✅ | — | — | — |
| `links.manage` (list/revoke all) | — | ✅ | own | — | — |
| `links.create` (guest/member/passwordless) | — | ✅ | ✅ (guest & passwordless, scoped to their rooms) | — | — |
| `guests.approve` | — | ✅ | ✅ (host) | — | — |
| `schedules.view` | — | ✅ | own + cohort | own | — |
| `schedules.manage` | — | ✅ | — | — | — |
| `attendance.view` | — | ✅ | own + cohort | own | — |
| `attendance.adjust` (direct change with reason) | — | ✅ | — | — | — |
| `corrections.request` | — | — | ✅ (cohort students) | ✅ (own) | — |
| `corrections.review` | — | ✅ | *(decision pending)* | — | — |
| `reports.view` | — | ✅ | cohort | own | — |
| `reports.export` / `reports.schedule` | — | ✅ | cohort export only | — | — |
| `recordings.start` | — | ✅ (if org allows) | ✅ (host, when org + room allow) | — | — |
| `recordings.view` | — | ✅ | own/hosted + cohort | own cohort's sessions | — |
| `drive.connect` / `recordings.retry` / `recordings.delete` | — | ✅ | — | — | — |
| `workspace.enter` / `rooms.enter` (subject to room rules) | — | ✅ | ✅ | ✅ | limited by link |
| `media.publish` (mic/camera/screen) | — | ✅ | ✅ | ✅ (room flags) | per link flags |
| `messages.use` | — | ✅ | ✅ | ✅ | — |
| `notifications.read` / `search.use` | ✅ | ✅ | ✅ | ✅ | — |

Rules: permissions are additive **claims resolved on the server per request** (not baked into long-lived tokens); *effective access = permission ∩ tenant ∩ resource scope (own/cohort) ∩ plan entitlement ∩ organization status (must be `Active|Trial`)*.

### 6.3 🆕 Domain state machines (implement as aggregate methods + tests; every transition is audited)

| Aggregate | States → transitions |
|---|---|
| **CompanyRegistrationRequest** | `Pending → Approved` (creates org + admin) · `Pending → Rejected(reason)`; terminal; re-application = new request |
| **Organization** | `PendingApproval → Trial|Active` (on approve) · `PendingApproval → Rejected` · `Trial → Active` (payment/plan) · `Trial → Expired/ReadOnly` · `Active ⇄ Suspended` · `* → Deleted` (offboarding, retention rules) |
| **Invitation** | `Pending → Accepted` · `Pending → Expired` (TTL) · `Pending → Revoked` · `Pending → Pending` (Resend rotates token) |
| **Membership** | `InvitePending → Active` · `Active ⇄ Suspended` · `Active|Suspended → Removed` |
| **AccessLink** | `Active → Used` (single-use) · `Active → Expired` · `Active → Revoked`; usage counter vs participant cap (cap reached ⇒ treated as exhausted) |
| **GuestJoinRequest** | `Requested → Approved|Denied|Cancelled|TimedOut` |
| **ScheduledSession** | `Scheduled → Live` (start) `→ Ended` (end) `→ Finalized` (end + verification window) · `Scheduled → Cancelled` (holiday/change) |
| **AttendanceRecord** | `Provisional(live status)` → `Final` at session finalization; `Final → Adjusted` only via audited adjustment (original kept) |
| **CorrectionRequest** | `Pending → Approved` (writes adjustment) · `Pending → Rejected` · `Pending → Withdrawn` |
| **Recording** | `Recording → Finalizing → Queued/Pending → Uploading → Uploaded` · `Uploading → Retrying(n≤5) → Uploading` · `Retrying(n=5) → Failed` · `Failed → Queued` (manual retry) · `* → Deleted` (retention) |
| **DriveConnection** | `NotConnected → Connected` · `Connected → Expired` (revoked/refresh failed) · `Connected → Disconnected` · `Expired → Connected` (re-authorize) |
| **Subscription** | `Trial → Active` · `Trial → Expired` · `Active → PastDue → Canceled|Active` · plan change creates a new period (proration rules TBD) |
| **OtpChallenge** | `Issued → Verified` (single use) · `Issued → Expired` · `Issued → Locked` (max attempts) |

### 6.4 🆕 Integration-event catalogue & service contracts

**Integration events (Wolverine outbox, versioned, in each module's `*.Contracts`)**

| Event | Producer | Consumers |
|---|---|---|
| `CompanyRegistrationSubmitted` / `Approved` / `Rejected` | Onboarding/Platform | Notifications (SMS/email), Audit, Tenancy (provision) |
| `OrganizationProvisioned` / `Suspended` | Tenancy | Billing (trial start), Workspaces (default rooms), Audit |
| `MemberInvited` / `InvitationAccepted` / `MembershipChanged` / `SessionsRevoked` | Tenancy/Identity | Notifications, World Server (kick/refresh), Audit, Reporting |
| `ScheduleChanged` / `SessionMaterialized` / `SessionCancelled` | Scheduling | Notifications, Attendance, Reporting |
| `SessionStarted` / `SessionEnded` / `AttendanceFinalized` | Scheduling/Attendance | Reporting rollups, Notifications (lateness alerts), Billing (usage) |
| `AttendanceAdjusted` / `CorrectionRequested` / `CorrectionDecided` | Attendance | Reporting, Notifications, Audit |
| `RoomRulesChanged` / `MapPublished` / `AccessLinkCreated|Used|Revoked` / `GuestApproved|Denied` | Workspaces | World Server, Audit, Billing (guest minutes) |
| `RecordingStarted` / `RecordingFinalized` / `UploadSucceeded|Failed|Retried` / `DriveConnectionChanged` | Recordings | Notifications, Reporting, Audit, Billing (storage GB) |
| `TrialEnding` / `SubscriptionChanged` / `UsageLimitReached` / `PaymentFailed` | Billing | Notifications, Tenancy (read-only mode), Audit |
| `PolicyChanged` | Tenancy | Attendance (recalculation), World Server (heartbeat interval) |

**World Server ↔ API contract**
- *Client → hub:* `JoinWorkspace(workspaceId, resumeToken?)`, `Move(intent)`, `EnterRoom(roomId)`, `LeaveRoom`, `SetPresence`, `StartBreak/EndBreak`, `SendChat`, `RequestGuestAccess`.
- *Hub → client:* `Snapshot(diff)`, `PresenceChanged`, `ProximityChanged`, `AccessDenied(roomId, reason)`, `ConnectionLost/Reconnected`, `RecordingStateChanged(consentRequired)`, `GuestRequestPending/Approved/Denied`, `Kicked(reason)`, `PolicyChanged(heartbeatSeconds)`.
- *World → API (service token, idempotent):* attendance signals via Redis Stream; guest minutes; recording-consent acknowledgements.
- *API → World:* room/map/policy cache invalidation via integration events; "kick/revoke" commands; read-only presence view in Redis for dashboards.

---

## 7. Data model (initial, per module)

> **Implemented in code:** all entities live in `src/Cirvo.Domain` (one folder per module); the generated full ERD and SQL are in `Docs/schema/` (`dotnet run --project tools/Cirvo.SchemaTool`). Migrations are created per phase.
>
> SRS §9 is explicitly "a starting model, not the final ERD". All tenant tables carry `tenant_id` (indexed, leading column in composite indexes), `created_at`, `updated_at`, `created_by`, `row_version`.

| Module / schema | Tables |
|---|---|
| `identity` | `users` (phone_e164, password_hash, status, verified_at), `credentials`, `sessions`, `refresh_tokens`, `otp_challenges`, `login_attempts` |
| `tenancy` | `organizations`, `organization_members`, `roles`, `permissions`, `role_permissions`, `teams`, `team_members`, `invitations` |
| `workspaces` | `workspaces`, `rooms`, `maps`, `map_versions`, `access_links`, `access_link_usages`, `guest_identities` |
| `scheduling` | `schedule_rules`, `schedule_rule_versions`, `scheduled_sessions`, `holidays`, `absences`, `policy_profiles` |
| `attendance` | `attendance_events` (append-only, partitioned), `attendance_sessions`, `connection_intervals`, `attendance_adjustments` |
| `reporting` | `daily_summaries`, `member_period_summaries`, `export_jobs`, `report_schedules`, `notification_deliveries` |
| `recordings` | `recordings`, `recording_consents`, `drive_connections`, `upload_attempts`, `recording_access_logs` |
| `billing` | `plans`, `plan_features`, `subscriptions`, `invoices`, `usage_records`, `payment_events` |
| `audit` | `audit_logs` (append-only, partitioned) |
| 🆕 `onboarding` (platform scope) | `company_registration_requests`, `contact_leads`, `help_articles` *(or external CMS)* |
| 🆕 `tenancy` (additions) | `teams`, `mentor_assignments`, `invitation_batches`, `organization_policies` (guest approval, default role, week start, language), `attendance_policies` (versioned: tz, grace, heartbeat_seconds, min_attendance_pct, verification_window, disconnect_grace, idle/breaks/alerts) |
| 🆕 `attendance` (additions) | `correction_requests`, `student_standing` (read model), `session_notes` (mentor → students) |
| 🆕 `workspaces` (additions) | `room_access_rules` (visibility, guests_allowed, mic/camera/screen/recording flags), `guest_minute_usage` |
| 🆕 `notifications` | `notifications`, `notification_preferences`, `notification_deliveries`, `device_push_tokens` *(future)* |
| 🆕 `billing` (additions) | `usage_meters` (seats, spaces, storage_gb, guest_minutes), `trials`, `payment_methods` (provider tokens only), `sales_leads` |
| `messaging` (Wolverine-managed, not tenant-scoped, excluded from RLS) | `wolverine_outgoing_envelopes` (outbox), `wolverine_incoming_envelopes` (inbox), `wolverine_dead_letters`, node/lock tables |
| `platform` (shared) | `idempotency_keys`, `hangfire.*`; *(fallback only if Wolverine spike fails: `outbox_messages`, `inbox_messages`)* |

Indexing rules: `(tenant_id, …)` composite on everything; partial indexes for active rows; `BRIN`/partition on time-series; `GIN` on JSONB settings only when queried.

---

## 8. API surface (Controllers, `/api/v1`)

| Controller | Key endpoints |
|---|---|
| `AuthController` | `POST login`, `refresh`, `logout`, `logout-all`, `password/forgot`, `password/verify-otp`, `password/reset`, `GET sessions`, `DELETE sessions/{id}` |
| `OrganizationsController` | `POST`, `GET {id}`, `PUT {id}`, settings, switch org |
| `MembersController` | list/search, invite, accept, suspend, change role, remove |
| `RolesController` | list roles/permissions (custom roles later) |
| `TeamsController` | CRUD, add/remove members |
| `WorkspacesController` / `RoomsController` / `MapsController` | CRUD, map versions, publish |
| `AccessLinksController` | create/list/revoke, `POST redeem` (anonymous, rate-limited), guest approvals |
| `SchedulesController` | rules CRUD, sessions list, exceptions, holidays, absences |
| `AttendanceController` | `GET me`, `GET members/{id}`, event ingestion (service-auth), `POST adjustments` |
| `ReportsController` | dashboard, member/team/org reports, `POST exports`, `GET exports/{id}` |
| `RecordingsController` | start/stop, list, details, retry upload, download/stream, delete |
| `IntegrationsController` | Drive connect/callback/status/disconnect/folder |
| `MediaController` | `POST token`, moderation actions |
| `BillingController` | plans, subscribe, change plan, portal, invoices, usage |
| `WebhooksController` | `livekit`, `billing/{provider}` (signature verified) |
| `PlatformAdminController` | orgs, plans, system health, audited support access |
| `AuditController` | query audit log (permission-gated) |
| 🆕 `PublicController` (anonymous, rate-limited, CAPTCHA) | `POST company-registrations`, `POST contact`, `GET help/articles`, `GET plans` (public pricing) |
| 🆕 `PlatformRegistrationsController` (super-admin) | list/filter requests, `POST {id}/approve`, `POST {id}/reject` (reason) |
| 🆕 `PlatformSettingsController` (super-admin) | global settings (default language, recording retention, session timeout), system status, platform KPIs |
| 🆕 `InvitationsController` | `POST bulk` (phones, team, role), resend, revoke, `GET {token}` (neutral validity), `POST {token}/accept` |
| 🆕 `CorrectionsController` | mentor/student `POST requests`; admin `GET requests`, `POST {id}/approve|reject`; direct `POST adjustments` |
| 🆕 `PoliciesController` | attendance policy (versioned) & organization preferences (`Save change`), dark-mode/Arabic preferences (user-level) |
| 🆕 `DashboardsController` | `GET admin/overview`, `students`, `mentor/home`, `student/home` (role-scoped read models) |
| 🆕 `NotificationsController` | list, mark read, preferences, unread counts (badges) |
| 🆕 `SearchController` | `GET search?q=` (⌘K) |
| 🆕 `MembersController` (additions) | `POST {id}/revoke-sessions` (reason), `GET pending-invites` |
| 🆕 `RoomsController` (additions) | `PUT {id}/access-rules`, `GET live-counts` |
| 🆕 `AccessLinksController` (additions) | statuses Active/Used/Expired/Revoked, KPI summary, create-in-world |
| 🆕 `BillingController` (additions) | `GET usage`, trial info, payment method, invoice PDF, plan comparison, sales lead |

Conventions: ProblemDetails errors, cursor/keyset pagination, `Idempotency-Key` on unsafe POSTs, ETag/If-Match for optimistic concurrency, consistent `error.code` catalogue, per-route rate-limit policies, OpenAPI examples shown in Scalar.

---

## 9. Hangfire jobs catalogue

| Job | Type | Queue | Notes |
|---|---|---|---|
| ~~`OutboxProcessorJob`~~ | *replaced by Wolverine's durability agent* | — | Wolverine relays outbox + recovers stuck/orphaned envelopes. Hangfire job exists **only** if the custom-outbox fallback is used |
| `GenerateScheduledSessionsJob` | recurring (daily + on change) | `default` | per tenant, DST-safe |
| `FinalizeAttendanceJob` | recurring (1 min) | `critical` | closes sessions after verification window; marks Absent |
| `HeartbeatFoldJob` | recurring (10 s) / BackgroundService | `critical` | Redis stream → intervals |
| `RecalculateAttendanceJob` | fire-and-forget | `default` | after adjustment/policy change |
| `RefreshReportRollupsJob` | recurring | `reports` | rollups/materialized views |
| `SendDailySummaryJob` / `SendWeeklySummaryJob` | recurring per tenant TZ | `notifications` | delivery logged |
| `LatenessAlertJob` | recurring | `notifications` | |
| `GenerateExportJob` | fire-and-forget | `reports` | CSV/XLSX → blob |
| `UploadRecordingToDriveJob` | fire-and-forget + retry | `recordings` | resumable, idempotent |
| `RecordingRetentionJob` | recurring | `maintenance` | |
| `ExpireLinksAndOtpsJob` | recurring | `maintenance` | |
| `DriveTokenHealthJob` | recurring | `maintenance` | detects revoked grants |
| `UsageMeteringJob` | recurring | `billing` | |
| `BillingReconciliationJob` | recurring | `billing` | |
| `PartitionMaintenanceJob` | recurring | `maintenance` | create future partitions |
| `CleanupTempFilesJob` | recurring | `maintenance` | |
| 🆕 `ExpireRegistrationAndInvitationJob` | recurring | `maintenance` | expires stale invitations; optional reminder for requests pending > N days |
| 🆕 `StudentStandingRefreshJob` | recurring / event-driven | `reports` | recompute On track / Watching / Below min. from attendance % vs `min_attendance_pct` |
| 🆕 `SendMentorLatenessAlertJob` | event-driven | `notifications` | when `lateness_alerts_for_mentors` is on |
| 🆕 `SendScheduleChangedNotificationJob` | event-driven | `notifications` | "You'll get a notification if anything changes" |
| 🆕 `RetentionPolicyJob` | recurring | `maintenance` | executes org/global retention (attendance data, recordings) → **writes audit record**; replaces ad-hoc "Delete data" with a controlled, audited action |
| 🆕 `TrialLifecycleJob` | recurring daily | `billing` | trial countdown notices, trial → paid/downgrade |
| 🆕 `GuestMinutesMeteringJob` | recurring | `billing` | aggregates guest-session minutes per org per month |
| 🆕 `ReportScheduleDispatchJob` | recurring (every 5 min) | `notifications` | fires per-org report email schedules at configured local time |

Hangfire rules: jobs take **ids only**, are **idempotent**, restore `TenantContext` via filter, use `DisableConcurrentExecution` where needed, separate **Worker host** scaled independently, dashboard secured (admin policy + IP allow-list), failed-job alerts to Sentry/Slack.

---

## 10. World Server design (summary)

- **Transport:** SignalR (WebSockets) + MessagePack; Redis backplane; sticky sessions by workspace.
- **Authority:** server owns positions. Client → `Move(intent)`; server clamps speed, checks collision/room ACL, rejects impossible deltas, rate-limits messages (token bucket per connection).
- **Tick loop:** fixed 10–20 Hz per active workspace; snapshot diff broadcast to interested clients only (area-of-interest by spatial hash).
- **State:** hot state in memory per shard + mirrored to Redis (presence, last position) for failover/rejoin.
- **Sharding:** workspace → shard via consistent hashing; shard registry in Redis; drain & handoff on deploy.
- **Security:** tenant-scoped groups; every hub method re-checks membership/permission; guests limited by link policy.
- **Attendance bridge:** emits `Joined/Heartbeat/Disconnected/Left` to Redis Stream consumed by Attendance (server-time stamped).
- **Failure:** reconnect with resume token; grace window before `Disconnected` is recorded to avoid flapping.

---

## 11. Testing strategy

| Level | Tools | Scope |
|---|---|---|
| Unit | xUnit, FluentAssertions, NSubstitute | domain logic, calculators, handlers (target ≥ 80–90% on Domain/Application) |
| Property-based | FsCheck | attendance interval maths, schedule generation |
| Integration | Testcontainers (Postgres, Redis), `WebApplicationFactory`, Respawn | repositories, EF configs, controllers, Hangfire jobs |
| Architecture | NetArchTest | layering, module boundaries, naming |
| **Tenant isolation** | custom reflective suite + SQL-level tests | see §11.3 — API, EF filters, RLS, cache, jobs, messaging, real-time, files |
| Contract | OpenAPI diff in CI | no accidental breaking changes |
| External-failure | WireMock.Net | Google/LiveKit/Stripe/SMS failures |
| **Security** | xUnit security suite, OWASP ZAP (baseline + API scan), `dotnet list package --vulnerable`, gitleaks, Trivy, CodeQL | see §11.2 |
| **Load / stress / spike / soak** | **NBomber** (HTTP + WebSocket scenarios), k6 as OSS fallback, Grafana/InfluxDB for results | see §11.1 |
| Time | `FakeTimeProvider` | all time-based logic |

### 11.1 Performance testing with NBomber (load · stress · spike · soak)

Project: `tests/Load/Cirvo.LoadTests` (console app, NBomber scenarios, shared `LoadTestContext` that seeds N tenants / M users via the real API or a seeding endpoint enabled only in the Load environment). Runs against a **production-like staging stack** (never against prod), with realistic data volumes (e.g. 100 tenants, 20k users, 5M attendance events).

> Licensing: verify NBomber's licence terms for commercial/organisation use before adopting; if unsuitable, the same scenarios are re-implemented in **k6** (OSS). Scenarios are written behind a thin `IScenarioFactory` so only the runner changes.

| Test type | Goal | Scenarios (NBomber) | Pass thresholds (initial — tune after baseline) |
|---|---|---|---|
| **Smoke** (every PR to `main`, 1 min) | Catch perf regressions early | login, `GET me`, dashboard, 1 WS join | p95 < 300 ms, 0 errors |
| **Load** (nightly, 30 min) | Expected peak traffic | login burst, dashboard/report queries, schedule list, attendance ingestion, CSV export start, media-token issue | API p95 < 400 ms, p99 < 1 s, error rate < 0.1 % |
| **Stress** (weekly) | Find the breaking point | ramp RPS until SLO breach (`RampingInject`) on API; ramp WS clients per World instance | Record max sustainable RPS / connections; **graceful** degradation (429/503, no data loss, no crash) |
| **Spike** (weekly) | Sudden surge (e.g. everyone joins at 6:00 PM session start — the real-world peak!) | 0 → N logins + WS joins + heartbeats in 60 s | Recovers < 2 min; no lost attendance events; lateness computed correctly under load |
| **Soak / endurance** (pre-release, 8–24 h; weekly 4 h) | Leaks & slow degradation | steady 60–70 % of peak: WS sessions with heartbeats, REST mix, Hangfire jobs, recordings uploads | memory/GC, DB connections, thread-pool, Redis memory, handle counts **flat**; p95 drift < 10 %; job & outbox queues drain; 0 stuck envelopes |
| **Capacity / scalability** (per release) | Prove scale-out | same load at 1, 2, 4 API pods & World shards | ~linear throughput gain; documents the **published concurrency target** (SRS §11, App. B) |

Dedicated scenarios:
1. **Auth** — login burst + brute-force profile (must hit rate limiter, not the DB), refresh-token rotation under concurrency.
2. **Attendance ingestion** — N users × heartbeat every 15–30 s; assert Redis-stream lag < 5 s and exact interval maths afterwards (data-correctness check, not only latency).
3. **World Server (WebSocket)** — NBomber WebSocket client: join workspace, move at 10 Hz, receive snapshots; measure tick duration, broadcast fan-out latency, dropped messages; reconnect storms (kill 30 % of connections at once).
4. **Reports** — dashboard & CSV export on 1M+ events; verifies rollup tables and keyset pagination hold.
5. **Recordings** — parallel Drive-upload jobs against a **fake Drive server** (WireMock/own stub with throttling + 429/5xx injection); verifies retry/backoff, no duplicates.
6. **Multi-tenant fairness (noisy neighbour)** — tenant A hammers the API at 10× while tenant B runs a normal profile; **B's p95 must stay within SLO** (validates per-tenant rate limits, RLS/index behaviour, per-tenant queues).
7. **Webhooks** — Stripe/LiveKit-style burst with duplicates and out-of-order events → inbox dedupe holds.

Pipeline & reporting: NBomber HTML/CSV reports archived per run; metrics sink to **InfluxDB/Prometheus → Grafana** next to API/DB/Redis/Hangfire/World Server dashboards; **thresholds fail the pipeline** (`NBomber` scenario `WithThresholds`); trend comparison vs. last release baseline; results feed the capacity numbers in the roadmap and in the runbooks.

### 11.2 Security test suite

Project: `tests/Security/Cirvo.SecurityTests` (xUnit + `WebApplicationFactory` + Testcontainers; runs on **every PR**), plus scheduled DAST/pen-test jobs.

| Area | Automated tests |
|---|---|
| **Authentication** | unknown phone ⇒ same response/timing as wrong password (no enumeration); lockout / progressive delay; OTP expiry, single-use, attempt cap, rate limit, no registered-number leak on `forgot`; refresh-token **reuse detection revokes the family**; logout-all invalidates access tokens immediately; JWT tampering (alg=none, wrong key, expired, wrong audience/issuer, missing `org_id`) rejected |
| **Authorization (BOLA/BFLA)** | **every controller action × every role** matrix generated by reflection: expected 200/403/404 is declared once (`[HasPermission]` metadata) and asserted; student cannot call admin/adjust endpoints; mentor cannot edit attendance history; guest limited to guest permissions; vertical + horizontal privilege-escalation attempts |
| **Access links** | expired/revoked/used passwordless token rejected; token bound to user+org+workspace (replay by another user fails); guest link never yields member identity; private link still requires membership; participant cap enforced under concurrency; **only the hash is stored** (DB assertion) and raw tokens never appear in logs |
| **Input & injection** | SQL injection payloads on every string/filter/sort param (parameterised only — assert no raw SQL concatenation via analyzer + payload tests); XSS/HTML in names & room labels sanitised/encoded on output and in emails/CSV (**CSV/formula injection** `=,+,-,@` neutralised in exports); path traversal on file/export endpoints; oversized payload, deep JSON, malformed content-type ⇒ 4xx not 500 |
| **Mass assignment / over-posting** | request DTOs cannot set `TenantId`, `Role`, `Status`, `CreatedBy`; reflective test: no entity types are bound in controllers |
| **SSRF / outbound** | URL inputs (webhook-out targets, avatar/asset URLs) blocked for private/link-local/metadata IP ranges; DNS-rebinding guard; allow-listed Google/LiveKit hosts only |
| **Webhooks** | invalid/missing signature ⇒ 401; replayed (old timestamp) ⇒ rejected; duplicate event id ⇒ processed once |
| **Secrets & crypto** | Drive OAuth tokens encrypted at rest (DB contains no plaintext); Argon2id params meet policy; no secrets in logs/config/repo (gitleaks in CI); data-protection keys not in image |
| **Transport & headers** | HSTS, CSP, `X-Content-Type-Options`, `Referrer-Policy`, no server banner; CORS allow-list (reject unknown origin, no `*` with credentials); cookies `Secure/HttpOnly/SameSite`; CSRF on cookie flows; TLS ≥ 1.2 |
| **Rate limiting / abuse** | per-IP, per-user, per-tenant, per-phone policies verified; headers `Retry-After`; WS message flood ⇒ throttled/disconnected; Hangfire dashboard & Scalar **not reachable** unauthenticated in prod config |
| **Error handling / info leak** | no stack traces, SQL, or internal IDs in ProblemDetails; 404 vs 403 policy consistent (no existence oracle across tenants) |
| **Audit & logging** | every audited action produces an immutable audit row with actor/time/before-after; audit table rejects `UPDATE/DELETE` for the app role; PII scrubbed from logs |
| **Real-time** | WS without/with expired token rejected; crafted `Move` outside bounds / into restricted room / teleport / speed-hack rejected; hub method calls for other tenant's workspace rejected; message-rate flood handled |
| **Supply chain** | `dotnet list package --vulnerable --include-transitive` fails build on High/Critical; Trivy on images; CodeQL; SBOM generated; Dependabot/Renovate |
| **DAST / pen-test** | **OWASP ZAP** baseline on PR, full API scan nightly against staging (OpenAPI-driven); manual/external pen-test before pilot (Phase 13); ASVS L2 checklist sign-off |

Security-test rules: every new endpoint **fails CI** until it is registered in the authorization matrix; every security bug gets a regression test first.

### 11.3 Tenant isolation test suite

Project: `tests/TenantIsolation/Cirvo.TenantIsolationTests` — a **hard release gate** (any failure blocks merge/release). Fixture seeds **Tenant A and Tenant B** with identical data shapes (same user counts, workspaces, schedules, recordings) so leaks are detectable.

| Layer | Tests |
|---|---|
| **HTTP / API (IDOR)** | Reflection enumerates **every controller route**; for each route taking an id (path/query/body) call it as a Tenant-A user with a Tenant-B resource id ⇒ must return **404 (preferred) / 403, never 200 and never body data**; list endpoints return only A rows; search/filter/sort/paging/export endpoints never include B; bulk endpoints reject mixed-tenant id lists |
| **Tenant context** | forged/missing `org_id` claim, forged `X-Organization-Id` for an org the user isn't a member of ⇒ rejected; switching org issues a new token; **body-supplied `tenantId` ignored** |
| **EF Core filters** | reflective: every `ITenantScoped` entity has the global filter; `TenantId` auto-set on insert; **update of `TenantId` blocked**; `IgnoreQueryFilters` usage found by an analyzer/arch test and allowed only in whitelisted platform services |
| **PostgreSQL RLS (SQL-level)** | connect as `cirvo_app` with **query filters disabled** and tenant = A ⇒ `SELECT/UPDATE/DELETE` on B rows affects 0 rows; no tenant set ⇒ 0 rows (fail-closed); every tenant table has `ENABLE` + `FORCE ROW LEVEL SECURITY` + policy (CI query on `pg_class`/`pg_policies`); app role has no `BYPASSRLS`/ownership; `INSERT` with another tenant's id rejected by `WITH CHECK` |
| **Connection pooling** | alternate A/B requests over **one pooled connection and via PgBouncer (transaction mode)**, high concurrency (parallel A/B) ⇒ zero context bleed (`SET LOCAL` verified); exception/rollback paths reset context |
| **Cache** | HybridCache keys always `t:{tenantId}:…`; A's cached dashboard never served to B; cache invalidation per tenant |
| **Hangfire jobs** | job executes with the tenant restored from its arguments; a job for A never reads B; missing tenant arg ⇒ job fails closed; recurring jobs iterate tenants individually |
| **Messaging (Wolverine outbox/inbox)** | message published by A carries A's tenant header; handler restores correct tenant+RLS; a message without tenant header is dead-lettered, not processed globally; inbox dedupe keyed per tenant |
| **Real-time (World Server)** | SignalR groups `t:{tenant}:w:{workspace}`; A cannot join/subscribe to B's workspace or room; presence/member lists contain only own tenant; media tokens scoped to `t:{tenant}:r:{room}` and rejected for other tenants' rooms |
| **Files / Drive / exports** | export blobs & recording paths namespaced per tenant; signed download URL for A's export fails for B; Drive connection of A never used for B's recordings; temp files cleaned |
| **Reports & read models** | rollup tables carry `tenant_id` and are RLS-protected; dashboard/aggregate queries (Dapper/raw SQL) **always** include tenant predicate — enforced by arch test banning raw SQL without the tenant helper, plus RLS as backstop |
| **Audit** | audit rows tagged with tenant; tenant A cannot read B's audit log; platform-admin access requires justification and is itself audited |
| **Platform admin scope** | `PlatformSuperAdmin` cross-tenant reads only via explicit audited scope; normal org admin can **never** escalate to cross-tenant |
| **Billing & webhooks** | Stripe/billing events mapped to the right tenant only via verified customer id; forged customer id ⇒ rejected |
| **Noisy neighbour / fairness** | covered in NBomber scenario 6 (§11.1) — performance isolation, not only data isolation |
| **Silo-tier tenant (when enabled)** | dedicated-DB tenant resolves its own connection string; no fallback to the pool DB on resolver failure (fail closed) |

Mutation guard: a CI job deliberately **disables** the query filter / RLS in a test build and asserts that the isolation suite **fails** — proves the tests actually detect leaks.

### 11.4 Test gates by pipeline stage

| Stage | Runs | Blocks |
|---|---|---|
| PR | unit · integration · architecture · **security suite** · **tenant-isolation suite** · ZAP baseline · dependency/secret/image scans · NBomber **smoke** | merge |
| Nightly (staging) | NBomber **load** · ZAP full API scan · isolation suite against deployed stack | release candidate |
| Weekly | NBomber **stress + spike + noisy-neighbour** · 4 h **soak** | release candidate |
| Pre-release / pre-pilot | 8–24 h **soak** · capacity run (1/2/4 pods) · external pen-test · restore drill · isolation mutation guard | production deploy |
| Per phase (Definition of Done) | every phase adds its own endpoints to the **authorization matrix**, isolation suite and (if hot-path) an NBomber scenario | phase exit |

---

## 12. Security checklist (maps to SRS §12)

- HTTPS only, HSTS, secure headers, strict CORS allow-list, CSRF protection for cookie flows.
- Argon2id + pepper; refresh-token rotation + reuse detection; session revocation; MFA-ready.
- OTP/link/invite tokens: random 256-bit, **hashed at rest**, never logged (log scrubbing destructuring policy).
- Server-side authorization on every request: permission + tenant + resource ownership.
- Encrypted secrets at rest (Data Protection / KMS envelope) for Drive OAuth tokens; minimal Google scopes.
- Webhook signature verification + replay protection (timestamp tolerance) + idempotency.
- Input validation everywhere (FluentValidation), DTO-only binding (no entity binding), request size limits.
- Audit log for: schedule edits, attendance adjustments, role changes, link create/revoke, Drive connection changes, recording access (SRS §12).
- Privacy: recording consent records, retention schedules, data export/erase per tenant & per user, PII minimization in logs and exports.
- Supply chain: pinned/locked packages (`packages.lock.json`), Dependabot/Renovate, SBOM, signed images.
- **Isolation in depth (five layers):** (1) tenant claim + membership check → (2) EF global filters → (3) PostgreSQL forced RLS with low-privilege role → (4) tenant-scoped cache/jobs/messages/real-time groups/files → (5) automated isolation + mutation-guard tests as a release gate (§11.3).
- **Abuse & resilience:** per-tenant quotas and rate limits, bounded queues/channels, WS message throttling, request/size/time limits, circuit breakers — validated by NBomber stress/spike/noisy-neighbour tests (§11.1).
- **Authorization matrix as code:** every endpoint declares its permission; CI fails if an endpoint is missing from the matrix or is reachable by an unauthorised role (§11.2).
- **Hardening of operational surfaces:** Hangfire dashboard, Scalar, health/metrics endpoints, Aspire/dev tools disabled or auth + IP-restricted outside dev.
- **Security regression policy:** each vulnerability gets a failing test first, then the fix; findings tracked to closure before pilot.
- 🆕 **Public security promises are testable contracts** (website *Security* page): every claim has an automated test — **12+ char password policy**, **OTP expires in 5 min**, **one generic sign-in error**, **attempt limits per number and per device**, **sessions revoked on every device on password change**, **TLS ≥ 1.2 and encryption at rest**, **staff access to customer data logged**, **retention policies delete automatically and log**, **audit log immutable**. If a claim can't be proven by a test, change the claim before launch.
- 🆕 **Registration/approval abuse:** anonymous company-registration endpoint is rate-limited, CAPTCHA-protected, deduplicated by phone, and never reveals whether a phone/company already exists.
- 🆕 **PII in lists:** admin lists show mobile numbers (to call late members) — gate with a permission, log exports, and mask by policy for roles that don't need them.

**🆕 Data retention matrix (proposed defaults — confirm per plan/market; deletion is always executed by `RetentionPolicyJob` and audited, never ad hoc):**

| Data | Default retention | Notes |
|---|---|---|
| Audit log | ≥ 2 years (immutable; archived to cold storage) | Never deleted by tenant action |
| Attendance events (raw) | 13 months online, then aggregated/archived | Matches "delete older than one year" action — which becomes a **policy**, not a button, **or** requires a second-admin confirmation |
| Attendance records / adjustments / correction requests | Life of the organization (aggregates kept after raw purge) | Reports must stay reproducible |
| Recordings (Drive files + metadata) | Per global/org setting (wireframe default **90 days**) | Deletes Drive file and temp copies; metadata tombstone kept |
| Temp recording files (blob) | Delete after successful upload; max 7 days if failed | |
| OTP challenges / login attempts | 30 days | Security forensics |
| Invitations / access-link usages | 12 months | |
| Contact leads / registration requests | 24 months (rejected: 12 months) | |
| Exports (CSV/XLSX) | 24 hours | Signed, expiring links |
| Notification delivery logs | 90 days | |
| Org data after cancellation | 30-day read-only grace → export offered → hard delete (documented, audited) | |

---

## 13. Observability & operations

- **Logs:** Serilog JSON → Seq/Loki; enrichers `TenantId`, `UserId`, `CorrelationId`; PII scrubber.
- **Traces/metrics:** OpenTelemetry (ASP.NET, EF, HttpClient, Hangfire, Redis, SignalR) → Grafana stack; custom metrics: `attendance_events_ingested`, `heartbeat_lag`, `upload_attempts{status}`, `ws_connections`, `tick_duration`, `job_failures`.
- **Dashboards:** API RED metrics, DB, Redis, Hangfire queues, World Server, LiveKit, upload funnel.
- **Alerts:** error budget burn, queue depth, failed uploads, revoked Drive grants, webhook failures, DB replication lag, cert expiry.
- **Operational endpoints:** `/health/live`, `/health/ready`, Hangfire dashboard (secured), Scalar docs (non-prod / auth-gated).

---

### 13.1 🆕 Initial SLO and recovery targets (proposals — to be validated by the NBomber campaign, SRS §11 leaves numbers open)

| Area | Target |
|---|---|
| API availability | 99.9 % monthly |
| API latency (non-export) | p95 < 400 ms · p99 < 1 s |
| Login (password) | p95 < 500 ms; OTP SMS delivered p95 < 30 s |
| World Server | join p95 < 2 s · snapshot delivery p95 < 150 ms · tick overrun < 1 % |
| Attendance | events visible in dashboards < 5 s; **finalization within 2 min** of verification-window end |
| Recording upload | first-attempt success ≥ 95 %; final success ≥ 99 % within 24 h; no duplicates (0 tolerance) |
| Exports | CSV of 10k rows < 30 s |
| **RPO / RTO** | **RPO ≤ 5 min** (Postgres PITR) · **RTO ≤ 1 h** API/DB, ≤ 15 min World Server (stateless re-shard) |
| Business metrics to alert on | pending registrations > N days, failed uploads, OTP failure rate, finalization lag, Drive grants expired, trials ending without payment method |

---

## 14. Scalability plan

| Concern | Strategy |
|---|---|
| API | Stateless, horizontal pods behind LB; HPA on CPU/RPS (KEDA for queue-based scaling of Worker) |
| Workers | Separate `Cirvo.Worker` deployment; scale per Hangfire queue (`recordings`, `reports`) |
| World Server | Shard by workspace; scale by concurrent connections; Redis backplane/state; per-shard capacity measured by load test |
| Media | LiveKit cluster scaled independently (SFU); egress workers separate |
| DB | PgBouncer, read replica for reports, partitioned time-series tables, rollup tables, tenant-leading indexes; **tenant → dedicated DB** path for large customers |
| Cache | HybridCache L1+L2, tenant-keyed, event-driven invalidation |
| Hot paths | Heartbeats via Redis streams, batch writes; movement never touches the REST API (SRS §11) |
| Backpressure | Rate limits per tenant/plan, bounded channels, circuit breakers |
| Cost control | Media/recording usage metering feeds plan limits (SRS §15) |

---

## 15. Risks, open decisions, Definition of Done

**Top risks & mitigations** (from SRS §15): recording complexity → decide topology in Phase 0 (ADR-005) and test long meetings; misleading metrics → separate connected/active/media time & label honestly; tenant leakage → query filters + RLS + isolation test suite; Google OAuth limits → minimal scopes, verification lead time (**start Google consent-screen verification early** — can take weeks); unexpected media costs → metering; DST/timezone bugs → NodaTime + dedicated tests.

**Open decisions to close before the phase that needs them**

| Decision | Needed by |
|---|---|
| Phone uniqueness: global vs per-organization account model | Phase 2 |
| SMS/OTP provider & cost model | Phase 2 |
| Mentor *sessions* vs *shift* attendance semantics | Phase 5 |
| Recording trigger (host-start vs auto) + consent rules | Phase 10 |
| Drive ownership (per-org, per SRS recommendation) | Phase 10 |
| Initial concurrency target | Phase 8 |
| Payment provider + market/currency | Phase 11 |
| Retention periods per plan | Phase 10/11 |
| Hosting cloud/region & privacy law | Phase 0/14 |
| 🆕 **Product name:** Cirvo vs Cirvo (domains, namespaces, repo) | Phase 0 |
| 🆕 Who reviews company registrations, SLA, what is verified, notification channel | Phase 3b |
| 🆕 Password policy final (12+ vs 8) · OTP length (6 recommended) · resend cooldown | Phase 2 |
| 🆕 Seat cap vs "unlimited members" (Academy shows 46 / 60) · behavior at 100 % of seats/storage/guest minutes | Phase 11 |
| 🆕 Fill "Not listed" plan cells (CSV export on paid plans, guest links on Starter) | Phase 11 |
| 🆕 Verification-window length and reconnect grace window (defaults) | Phase 6 |
| 🆕 Do optional sessions (office hours) count toward attendance %? | Phase 5 |
| 🆕 Who approves correction requests (any admin vs cohort mentor)? | Phase 6 |
| 🆕 "Delete attendance data older than one year": hard delete vs archive vs retention-job-only; default retention per plan | Phase 6/13 |
| 🆕 Guest approval precedence (org policy vs per-link) | Phase 4 |
| 🆕 Launch market confirmed Egypt (+20, Africa/Cairo, USD) — wireframes showed Kuwait; SMS provider for Egypt | Phase 2 |
| 🆕 Messaging in MVP or behind a flag? Help-center content: CMS or in-app? | Phase 12b |
| 🆕 Dark mode / Arabic: per-user or per-org preference? | Phase 12b |
| 🆕 2D world model (isometric with rotate/zoom) → authoritative coordinate & collision model | Phase 8 |
| 🆕 **Definition of "first verified join"** for attendance: joining the workspace? entering the session's room? both? (affects lateness for Studio A cohorts) — *recommend: first heartbeat-confirmed presence in the workspace after session start−early-window* | Phase 6 (ADR-010) |
| 🆕 **Early-join window:** is a join before scheduled start counted (design shows 5:55 PM joins → 0 lateness)? | Phase 6 |
| 🆕 **Seat definition** for billing/caps: active members incl. mentors? invited-pending? guests excluded? | Phase 11 (ADR-011) |
| 🆕 **Account model recommendation:** phone unique **globally**, **one active organization per user** (the design shows a single org per account); multi-org later behind a flag | Phase 2 (ADR-007) |
| 🆕 Do students get e-mail addresses at all (design is phone-only)? Which role receives e-mail summaries/invoices — admin only? | Phase 12b |
| 🆕 Retention matrix defaults (§12) and who may trigger "Delete data" | Phase 6/13 (ADR-009) |

**Definition of Done (every story, SRS §17):** acceptance criteria met · code reviewed · tests pass (unit + integration + **security + tenant-isolation**; new endpoints added to the authorization matrix; hot paths get an NBomber scenario) · authorization/tenant/validation tested · logs/metrics/error states in place · docs & runbooks updated · no known critical security defects · product owner accepted.

---

## 16. Suggested timeline (summary)

| Weeks | Phases |
|---|---|
| 1 | P0 Foundations |
| 2 | P1 Building blocks |
| 3–4 | P2 Identity |
| 4–5 | P3 Tenancy & RBAC |
| 5–6 | 🆕 **P3b Company registration & approval, teams, bulk invitations, Super-Admin console** (can overlap P3 with a second engineer) |
| 6–7 | P4 Workspaces & links |
| 7–8 | P5 Scheduling |
| 8–10 | P6 Attendance engine |
| 10–11 | P7 Reporting |
| 10–13 | P8 World Server |
| 13–14 | P9 Media |
| 14–15 | P10 Recording + Drive |
| 15–16 | P11 Billing (entitlements/trial first; gateway after pilot) |
| 16–18 | P13 Hardening (P12/12b features in parallel from week 10) |
| 18+ | P14 Pilot & launch |

> Phases 7, 8 and 9 can overlap once Phase 6's event contract is frozen; Phase 11 can start earlier with a second engineer. 🆕 **Phase 12b** (notifications, search, i18n/RTL, public-website back-office) runs in parallel with Phases 7–11; the Figma audit adds roughly **+2 weeks**, so plan **~18 weeks to pilot** for 2–3 engineers.

---

## 17. Immediate next steps

1. Confirm: **Scalar** = API docs UI; **Mediator (source-gen)** instead of MediatR; **separate .NET World Server** instead of Node.
2. Answer the Phase-2 blockers (phone uniqueness, SMS provider for Egypt, password/OTP policy).
3. 🆕 Decide the **product name** (Cirvo vs Cirvo) and the **registration-approval** workflow owner (Phase 3b).
4. 🆕 Ask design to close the gaps listed in `FIGMA_BUSINESS_AUDIT.md` §8 (super-admin UI, "request sent" screen, correction-request inbox, plan matrix "Not listed" cells).
5. I scaffold **Phase 0 + Phase 1** in this repo (solution, building blocks, CI, Aspire, sample slice).
