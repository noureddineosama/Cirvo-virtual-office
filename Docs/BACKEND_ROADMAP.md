# Cirvo Virtual Office SaaS — Backend Roadmap v3 (production-first)

> **Goal:** a secure, multi-tenant, production-ready .NET 11 backend for virtual offices where **attendance is the product**: schedules, verified presence, corrections, reports, recordings and billing limits. It is **contract-first**, so a frontend can build against a published contract (OpenAPI, typed client, mock server, sandbox) from the first day of every phase.
> **v3 replaces v2.** The full v2 task lists (with SRS and Figma references) are kept in [`archive/BACKEND_ROADMAP_v2-detailed.md`](archive/BACKEND_ROADMAP_v2-detailed.md). Supporting docs: [`adr/`](adr/), [`open-decisions.md`](open-decisions.md), [`threat-model.md`](threat-model.md), [`schema/ERD.md`](schema/ERD.md).

---

## 1. Principles

1. **Ship a working pilot first.** Everything not needed by a school/company running real sessions on day one is deferred (section 11).
2. **Business logic lives in `Domain` and `Application` only.** Technical details (EF, Redis, Wolverine, Hangfire, LiveKit, Google) live in `Infrastructure`. The `Api` is thin.
3. **Security and tenant isolation are never "later".** Every phase ships with its authorization-matrix rows, isolation tests and audit entries.
4. **One branch and one PR per release** (one or two phases). A release merges only when its exit gate is green.
5. **Decide fast.** Open product questions have a default (section 10); we build on the default and change it only if the product owner overrides it.
6. **Contract-first for the frontend.** The first PR of every phase publishes its OpenAPI changes, so the frontend is never blocked on backend code (section 3.1).

---

## 2. Where we are (2026-12-20)

| Area | State |
|---|---|
| Architecture | 4-layer Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`), CQRS with an in-house dispatcher and pipeline behaviors, one `AppDbContext`. Reorganized in **PR #8** (merged) and API composition root cleaned in **PR #9**. |
| Domain | All 13 modules modeled (72 tables, one `InitialSchema` migration + `platform` schema), one type per file, strongly typed ids, `Result` and error codes. Ping sample slice verified end to end; Phase 2 (Identity & authentication) is next. |
| Multi-tenancy | Query filters, tenant interceptors, per-transaction tenant setting, tenant propagation to jobs and messages, and **forced row-level security plus the organization foreign key on all 52 tenant tables** — **verified in Docker** by `Cirvo.TenantIsolationTests` (15/15 passing). See section 3.2. |
| Platform plumbing | Wolverine outbox/inbox (`TypeLoadMode.Dynamic` in-memory codegen), Hangfire, Redis, HybridCache, PostgreSQL-backed ASP.NET Data Protection key ring, fail-fast startup configuration validation, feature flags, error catalogue (en/ar), OpenTelemetry, health checks, security headers, OpenAPI 3.0 + Scalar. |
| CI/CD | Workflows exist (build, format, tests, vulnerable packages, gitleaks, CodeQL, Docker + Trivy, nightly ZAP). All 65 Release tests (`Cirvo.Tests`, `Cirvo.SecurityTests`, `Cirvo.TenantIsolationTests`, `Cirvo.IntegrationTests`) pass with 0 warnings and 0 vulnerable packages. |
| **Status** | **Phases 1–10 completed.** All 124 Release tests (`Cirvo.Tests` 73, `Cirvo.SecurityTests` 2, `Cirvo.TenantIsolationTests` 15, `Cirvo.IntegrationTests` 34) pass with 0 warnings and 0 errors. Ready for **Phase 11 — Production hardening and launch**. |

---

## 3. Architecture, stack and frontend contract

```
Api ─────────► Application ─────────► Domain
 └──► Infrastructure ──► Application      (Infrastructure implements Application's interfaces)
```

| Layer | Contains |
|---|---|
| **Domain** | Aggregates and entities (`<Module>/Entities`, `Events`, `ValueObjects`), `Common` (base types, ids), `Enums`, `Results`. No dependencies. |
| **Application** | `Features/<Module>/<UseCase>/` (command or query + handler + validator), `Behaviors/` (logging, tenant, authorization, feature gate, validation, idempotency, caching, transaction), `Common/` (Interfaces, Models, Constants, Errors, Helpers). |
| **Infrastructure** | `Persistence/*`, `Repositories`, `Idempotency`, `Identity`, `Tenancy`, `Caching`, `Messaging` (Wolverine), `Jobs` (Hangfire), `Redis`, `Dispatching`, `Webhooks`, `FeatureFlags`, and (new) `Sms`, `Email`, `Media`, `Storage`, `Google`, `Billing` adapters. |
| **Api** | Controllers (`ApiControllerBase`), `Contracts/`, `Middleware/`, `Extensions/`, `DependencyInjection.cs`. |
| **WorldServer** *(new host, Phase 8)* | SignalR real-time host: authoritative movement, presence, attendance signals. |

Stack: .NET 11 · ASP.NET Core controllers · EF Core 11 + Npgsql (PostgreSQL 17, RLS) · PgBouncer · Redis (cache, presence, streams, backplane) · Wolverine (outbox/inbox, integration events only) · Hangfire on PostgreSQL · FluentValidation · NodaTime · Serilog + OpenTelemetry · Scalar · LiveKit (media + egress) · Google Drive API · xUnit v3 + Testcontainers + NetArchTest + NBomber.

Rules enforced by architecture tests: Domain depends on nothing; Application never references Infrastructure, EF, ASP.NET or caching/queue libraries; controllers never touch repositories; features never depend on each other; behaviors never depend on features.

### 3.1 Frontend contract (what the frontend can rely on)

| Topic | Contract |
|---|---|
| **Contract-first** | Phase day 1: a PR with the OpenAPI changes (paths, schemas, examples, error codes). The frontend then builds against a generated **TypeScript client** and a **mock server** (Prism) while the backend is implemented. CI fails on a breaking OpenAPI change inside `/api/v1`. |
| Conventions | `/api/v1`, JSON; ids are UUID strings; times are ISO-8601 UTC; enums are strings; money is minor units + ISO currency; phones are E.164. Docs at `/scalar` (non-production). |
| Auth for the SPA | Access token (JWT, 10 min) in the response body, kept in memory. **Refresh token in an `HttpOnly; Secure; SameSite=Strict` cookie scoped to `/api/v1/auth`**, rotated on every use. CORS allows only configured origins, with credentials. |
| **Bootstrap** | `GET /me` returns the user, organization (status, plan, trial end), role, **resolved permissions**, entitlements and limits, feature flags, organization policy (time zone, week start, language, grace, minimum %) and server time. The UI builds menus and buttons from it, never from guesses. |
| Errors | RFC 9457 ProblemDetails with a stable `code`, localized `detail` (`Accept-Language: en` or `ar`), `traceId`, and field-level `errors` for validation. The **error-code catalogue** is exported as JSON with every release. |
| Lists and writes | Cursor pagination (`limit`, `cursor` → `items`, `nextCursor`), `sort`, documented filters; `Idempotency-Key` on unsafe POSTs; `ETag` / `If-Match` on editable resources; **`429` carries `Retry-After`**. Large exports are jobs. |
| Real-time | The World Server hub contract is published as **AsyncAPI + TypeScript types**. The socket opens with a **one-time ticket** from `POST /realtime/ticket` (never the JWT in the URL). In-app notifications and live counts arrive on the same connection and fall back to polling `GET /notifications?since=`. |
| Files | Uploads (map assets) and downloads (CSV exports, recordings) use **pre-signed or signed expiring URLs**; size and type limits are in the OpenAPI schema. Recordings open through a permission-checked link. |
| Environments | `dev` (local compose) · `staging` = the **frontend sandbox**: seeded demo organization with **one account per role** and a fake SMS sink that exposes the last OTP (non-production only) · `prod`. CORS origins, cookie domain and CSP are set per environment. |
| Versioning | Additive changes only inside `v1`; a breaking change means `v2`; deprecations are announced with `Deprecation` / `Sunset` headers; one changelog entry per release. |

### 3.2 Multi-tenancy strategy

Tenant = **Organization**. Pool model (ADR-002): one database, one schema, `tenant_id` on every tenant table, enforced in layers so a bug in one cannot leak data.

| Layer | Mechanism |
|---|---|
| Resolution | The tenant comes **only** from the validated token's `org_id` claim, never from a body or an unvalidated header. `TenantResolutionBehavior` fails closed for tenant-scoped requests. Jobs and messages carry the tenant and restore it (Hangfire filters, Wolverine middleware). |
| EF Core | Tenant entities implement `ITenantScoped`; a global query filter applies to all of them; `TenantInterceptor` sets `tenant_id` on insert and rejects changes to it. |
| Database | `app.tenant_id` is set per transaction with `set_config(..., true)` (safe behind PgBouncer). Every tenant table has `ENABLE` + `FORCE ROW LEVEL SECURITY` and the `tenant_isolation` policy (no tenant set ⇒ zero rows). The app connects as the low-privilege `cirvo_app` role (not owner, no `BYPASSRLS`); migrations run as the owner. |
| Schema | Composite keys start with `tenant_id`; foreign keys between tenant tables include `tenant_id`; `tenant_id → organizations(id)` on every tenant table. |
| Platform scope | Super Admin access is a separate scope, reason-required and audited (`SupportAccessGrant`). Nothing outside it bypasses the filter. |
| Beyond the database | Cache keys `t:{tenantId}:…`; Drive credentials per organization; SignalR groups `t:{tenantId}:w:{workspaceId}`; rate limits and quotas per tenant. |
| Scale-out | A dedicated database for a large customer is possible later; schema-per-tenant is rejected (ADR-002). |
| Proof | A Docker-free test checks that the migrations protect every tenant table; the Docker suite checks behavior (cross-tenant read, write and reference attempts, pooled-connection concurrency, a mutation guard). **Every new tenant table must call `ProtectTenantTable` in its migration**, or the build fails. |

---

## 4. Roles and permissions

Five roles. Permissions are **claims resolved on the server per request**, never baked into long-lived tokens.
**Effective access = permission ∩ tenant ∩ resource scope (own / cohort) ∩ plan entitlement ∩ organization status (`Active` or `Trial`).**

Legend: ✅ whole own organization · **own** · **cohort** (the mentor's teams) · — denied · 🔒 platform scope, reason required and audited.

| Capability | Super Admin | Org Admin | Mentor | Student | Guest |
|---|---|---|---|---|---|
| Review registrations, manage organizations, global settings, platform health | ✅ | — | — | — | — |
| Support access to customer data | 🔒 | — | — | — | — |
| Organization settings (attendance policy, guest policy, language, time zone) | — | ✅ | — | — | — |
| Billing view and manage | — | ✅ | — | — | — |
| Audit log | — | ✅ | — | — | — |
| Members: invite, change role, suspend, remove, revoke sessions | — | ✅ | — | — | — |
| Teams and mentor assignment | — | ✅ | — | — | — |
| Members: view | — | ✅ | cohort | — | — |
| Rooms and maps | — | ✅ | — | — | — |
| Access links: create | — | ✅ | ✅ (guest and passwordless, own rooms) | — | — |
| Access links: list and revoke | — | ✅ | own | — | — |
| Approve guests | — | ✅ | ✅ (host) | — | — |
| Schedules: manage | — | ✅ | — | — | — |
| Schedules and attendance: view | — | ✅ | own + cohort | own | — |
| Attendance: direct adjustment (reason required) | — | ✅ | — | — | — |
| Corrections: request | — | — | ✅ (cohort) | ✅ (own) | — |
| Corrections: review | — | ✅ | — | — | — |
| Reports: view | — | ✅ | cohort | own | — |
| Reports: export and schedule | — | ✅ | cohort export | — | — |
| Recordings: start | — | ✅ (if org allows) | ✅ (host, if org and room allow) | — | — |
| Recordings: view | — | ✅ | hosted + cohort | own cohort | — |
| Drive connect, retry, delete recordings | — | ✅ | — | — | — |
| Enter workspace and rooms, publish media | — | ✅ | ✅ | ✅ (room flags) | per link |
| Notifications | ✅ | ✅ | ✅ | ✅ | — |

Every row becomes a seeded permission and a row in the **authorization-matrix test**, which fails if any endpoint has no policy.

---

## 5. Release plan (one branch and one PR per release)

| Release | Phases | Branch | Merge gate |
|---|---|---|---|
| **R1** | 1 Stabilize · 2 Identity & auth | `phase/1-2-foundation-identity` | Compose stack up; all existing tests green in Docker; login, OTP, refresh, revoke tested |
| **R2** | 3 Tenancy, RBAC & onboarding | `phase/3-tenancy-onboarding` | Register → approve → admin signs in → bulk invite → student signs in; isolation suite green |
| **R3** | 4 Workspaces & links · 5 Scheduling | `phase/4-5-workspaces-scheduling` | Link and DST/midnight boundary tests green |
| **R4** | 6 Attendance engine | `phase/6-attendance` | All attendance acceptance cases and property tests green |
| **R5** | 7 Reporting & notifications | `phase/7-reporting` | Reports reconcile with fixtures; role-scoped dashboards |
| **R6** | 8 World Server & media | `phase/8-realtime-media` | Two clients see consistent state; crafted moves rejected; first load numbers |
| **R7** | 9 Recording & Drive · 10 Billing entitlements | `phase/9-10-recording-billing` | Drive failure-mode tests green; limits enforced |
| **R8** | 11 Hardening & launch | `phase/11-production` | Section 7 checklist 100 %; pilot sign-off |

Every release also publishes its **OpenAPI, TypeScript client, error catalogue and a changelog entry** (section 3.1).

The per-phase durations below are **effort for one engineer** (about 21 engineer-weeks in total). The critical path is P1 → P2 → P3 → P5 → P6 → P7 → P11 (≈ 13 weeks); with 3 engineers working the tracks below in parallel plus an integration buffer, the estimate is **about 14–15 weeks to pilot** (down from ~18 in v2). It holds only if scope stays as written.

| Track | Weeks 1–3 | Weeks 4–7 | Weeks 8–11 | Weeks 12–14 |
|---|---|---|---|---|
| **A — API core** (business logic) | P1 · P2 | P3 · P5 | P6 · P7 | P11 hardening (lead) |
| **B — Real-time and media** | World Server skeleton, spikes | P8 | P8 finish · P9 recording | P11 load, stress, soak |
| **C — Platform and features** | P1 Docker and CI · notification service | P4 (after P2 tokens) | P10 billing entitlements | P11 IaC, backups, runbooks, pilot |

---

## 6. Phases

Each phase lists **business rules that must be implemented exactly**, the **API**, the **tests**, and the **exit gate**. The schema already exists; phases add use cases, endpoints, adapters and (only if needed) additive migrations.

### Phase 1 — Stabilize and verify the foundation ✅ Completed (PR #9)
- [x] Run and fix **all** unit, architecture, security, tenant-isolation, and integration tests in Docker (`dotnet test --solution Cirvo.slnx -c Release`: **65/65 passing**); verified Wolverine outbox → consumer in the right tenant using in-memory `TypeLoadMode.Dynamic` (no generated files in `Cirvo.Api`, read-only container safe).
- [x] Complete and verify the Ping vertical slice end to end against real PostgreSQL + Redis (`/health/live`, `/health/ready`, `/api/v1/ping`, authenticated `POST /api/v1/pings` and `GET /api/v1/pings/{id}` under RLS).
- [x] Clean API layer composition root (`Cirvo.Api/DependencyInjection.cs`, dedicated `OpenApiExtensions.cs`, 13-line `Program.cs`, CORS with `.AllowCredentials()`, and `tests/Directory.Build.props` routing `TestResults` to `tests/TestResults`).
- [x] API conventions doc ([`Docs/api-conventions.md`](api-conventions.md)): cursor pagination, `Idempotency-Key`, ETag/`If-Match`, UTC in API, phone E.164, money in minor units.
- [x] Add the **authorization-matrix test harness** (`AuthorizationMatrixTests`) and the **OpenAPI contract test** (`ContractTests` against `Cirvo.Api`'s `/openapi/v1.json`) so later phases only add rows.
- [x] **Fail-fast configuration & shared Data Protection:** `StartupConfigurationValidator` refuses startup without required secrets, connection strings, or valid CORS origins (verified by `StartupConfigurationTests`); ASP.NET **Data Protection key ring** is persisted in PostgreSQL (`PostgresXmlRepository`, verified by `DataProtectionTests`).
- [x] Define `ISmsSender` and `IEmailSender` interfaces in `Cirvo.Application` (no demo seed data or fake dev endpoints — real PostgreSQL connection and EF Core migrations only).
- [x] **Gate:** Release build (0 warnings, 0 errors), `dotnet format --verify-no-changes`, vulnerable-package scan (0 vulnerabilities), and full Docker test suite (65/65) all green.

### Phase 2 — Identity and authentication (≈ 2 weeks) ✅ Done
Rules
- [x] Accounts are **created by invitation only**; students never self-register. User states: `Invited → Active → Suspended`.
- [x] Phone is globally unique (E.164, libphonenumber). Passwords: **Argon2id** + pepper, minimum **12** characters, same rule on register, reset and admin-created accounts.
- [x] Login: one **generic error** for unknown phone or wrong password (constant-time, dummy hash). Only after credentials are verified may the API answer `OrganizationPending` or `OrganizationRejected`.
- [x] Tokens: JWT access (10 min) + **rotating refresh token** (hashed, family tracking, reuse ⇒ revoke the family); per-organization idle timeout (default 30 min) enforced on refresh. The refresh token travels in an `HttpOnly` cookie (section 3.1).
- [x] OTP (reset, phone change): 6 digits, hashed, TTL 5 min, single use, max 5 attempts, 60 s resend cooldown. `forgot` always answers 202.
- [x] Limits per phone, per device and per IP (Redis sliding window) plus global and daily SMS caps and a destination-country allow-list (anti SMS-pumping). A circuit breaker keeps password login working when the SMS provider fails.
- [x] Sessions: list (cursor-paginated), logout, logout-all, **admin revoke with reason**, **revoke all on password change or reset**.
- [x] Phone change: self-service needs OTP to the new number plus current password; admin change needs a reason, revokes sessions, notifies the old number.
- [x] Store terms and privacy version, timestamp and IP on acceptance.

API: `POST /auth/login|refresh|logout`, `POST /auth/password/forgot|verify-otp|reset|change`, `GET|DELETE /auth/sessions`, `DELETE /auth/sessions/{id}`, `POST /members/{id}/revoke-sessions`, `POST /auth/phone/change/request-otp`, `POST /auth/phone/change`, `POST /members/{id}/phone/change`.
Adapters: `ISmsSender` (`GuardedSmsSender` + `FakeSmsTransport`; live Egypt provider plugs into `ISmsTransport`), `IPasswordHasher` (`Argon2PasswordHasher`), `IJwtTokenService` (`JwtTokenService`), `IPhoneNumberParser` (`LibPhoneNumberParser`).
Tests: unregistered phone cannot sign in · OTP expiry, reuse and lockout · refresh reuse detection · rate limits · timing equalization · no enumeration · session revocation · cross-tenant member isolation.
**Gate:** ✅ All 87 tests green (Unit, Architecture, Security, Tenant Isolation, and Docker Integration); every auth/member endpoint in the authorization matrix.

### Phase 3 — Tenancy, RBAC and onboarding (≈ 2 weeks) ✅ Done
Rules
- [x] **Company registration is a request.** `Pending → Approved` (provisions organization, first Org Admin, default policies, **14-day trial**, default workspace and rooms) or `Pending → Rejected(reason)`. The applicant cannot approve their own request; re-application is a new request.
- [x] Organization states: `PendingApproval → Trial|Active`, `Trial → Active|ReadOnly`, `Active ⇄ Suspended`, `Rejected`. Only `Active` and `Trial` organizations can create content.
- [x] Roles and permissions are seeded from section 4; `[HasPermission]` (`IRequirePermission`) + resource-scope checks (own, cohort) on every handler.
- [x] Teams (cohorts) with one mentor assignment per student team; student standing is derived later from attendance.
- [x] **Bulk SMS invitations:** paste phone numbers, pick team and role, per-row result, dedupe, `Pending → Accepted|Expired|Revoked`, resend rotates the token. Tokens are single-use, hashed, bound to phone + organization.
- [x] Membership: `InvitePending → Active ⇄ Suspended → Removed`. One active organization per user.
- [x] **Audit log** is append-only (no UPDATE/DELETE grants), written for every sensitive action.
- [x] Super Admin: review queue, organization list and tenant lookup, suspend or reactivate, global settings (recording retention default 90 days, session timeout), support access only with a reason (`SupportAccessGrant`).
- [x] **`GET /me`** (section 3.1) returns user, org, role, permissions, feature flags, policies, and server time.
- [x] **Public back-office:** `POST /public/contact` (`ContactLead`), `GET /public/help-articles` (`HelpArticle`), and `POST /public/sales-leads` (`SalesLead`).

API: `/me`, `/public/company-registrations`, `/public/contact`, `/public/sales-leads`, `/public/help-articles`, `/platform/registrations`, `/platform/organizations`, `/platform/settings`, `/platform/support-access`, `/organization`, `/members`, `/members/invitations`, `/teams`, `/audit`.
Tests: unapproved/suspended organization cannot create content · cross-tenant access impossible · permission matrix rows · invitation token rules · end-to-end onboarding scenario.
**Gate:** ✅ All 90 tests green; end-to-end onboarding scenario passes; isolation suite green.

### Phase 4 — Workspaces, rooms and access links (≈ 1.5 weeks) ✅ Done
Rules
- [x] Workspace and room CRUD, map versioning with schema validation, room visibility `Public | MembersOnly | PrivateInviteOnly`, `GuestsAllowed`, capabilities (mic, camera, screen share, recording allowed).
- [x] **Four link types:** private workspace, public guest, member invitation, passwordless. 256-bit random token, **only the SHA-256 hash stored**, never logged. Passwordless links live ≤ 15 min, single use, consumed atomically. A private link only *locates* the workspace; authentication and membership are still enforced.
- [x] Link settings: expiry, participant cap, host approval, mic/camera/screen/chat; states `Active → Used|Expired|Revoked`. The status endpoint returns one neutral answer (`404 link.invalid`) for any unusable link.
- [x] **Guests** have a separate identity and a restricted permission set (`guest.enter` only); they never carry student or mentor privileges and are excluded from attendance.
- [x] Guest policy: the organization setting is the floor; a link can only be stricter. Host approval queue (`GET/POST /access-links/guest-requests`).
- [x] Guest-minute metering for billing (`POST /workspaces/guest-minutes`). Expiry job (`ExpireInvitationsJob`). Every link use and revocation is audited.

Tests: guest link grants guest permissions only · revoked, expired or used token is unusable · private link gives no bypass · cap enforcement under concurrency.
**Gate:** ✅ All 90 tests green; concurrency cap enforcement, policy floor, and private-link auth tests pass.

### Phase 5 — Scheduling (≈ 1.5 weeks) ✅ Done
Rules
- Recurring weekly rules (days, local start/end, IANA time zone, grace, breaks), one-off, extra and optional sessions (office hours are **reported separately**), holidays, approved absences (⇒ `Excused`). The organization sets the week start (Saturday by default).
- A **generator job** materializes `ScheduledSession` rows N days ahead with **UTC times and a policy snapshot** (grace, heartbeat, minimum %, verification window). Past sessions are never rewritten; changes apply forward only.
- DST-safe with NodaTime (spring-forward, fall-back, midnight crossing, time-zone change are tested).
- **A schedule never marks attendance.** Changes are audited with before/after and notify the affected members.
- States: `Scheduled → Live → Ended → Finalized`, `Scheduled → Cancelled`. Mentors can attach notes to a session (`SessionNote`).

API: `/schedules`, `/sessions`, `/holidays`, `/absences`, `GET /me/schedule`, team calendar, conflict check.
**Gate:** boundary tests (DST, midnight, time-zone change) green; historic sessions immutable.

### Phase 6 — Attendance engine (≈ 2 weeks) ✅ Done
This is the core of the product. The calculator is a **pure, deterministic domain service** (no I/O).
Rules
- Server time is the source of truth; client timestamps are advisory. Events are append-only and idempotent by `event_id`.
- *First verified join* = first heartbeat-confirmed presence in the workspace after `start − early window` (default 15 min before start).
- `raw lateness = max(0, first_verified_join − start)` · `counted lateness = max(0, raw − grace)`.
- Statuses: `OnTime`, `Late`, `Absent`, `Partial`, `Excused`, `PendingReview`. **Absent is only decided after session end + verification window (30 min).** Statuses are provisional until finalization (`is_final`, `finalizes_at`).
- Connected time merges intervals (a reconnect never double counts); a **reconnect grace of 90 s (3 missed heartbeats)** keeps time counting. Breaks, idle and audio/video participation are reported separately. Metrics are labeled "connected time", never "worked time".
- One active connection per user per workspace (newest wins). Left-early detection ⇒ `Partial`.
- **Adjustments:** permission `attendance.adjust`, mandatory reason, before/after snapshot, audited; the original events are never deleted. Students and mentors cannot change their own history.
- **Correction requests:** `Pending → Approved|Rejected|Withdrawn`; mentor "request edit", student "request review"; an org admin approves; approval writes an adjustment.
- Student standing from attendance %: `OnTrack | Watching | BelowMinimum | UnderReview` (minimum 80 %).
- Heartbeats flow World Server → Redis stream → batch consumer → intervals (never one row per heartbeat). Recalculation is idempotent when policy or adjustments change. Finalization job runs within 2 min of the window end.

Acceptance cases: 6:00 start + 10 min grace → 6:07 is On Time with 0 counted · 6:15 is Late with 5 counted · reconnect never double counts · schedule alone ≠ present · correction needs a reason and an audit entry.
Tests: FsCheck properties (sum of intervals ≤ session window, order independence, idempotency), DST sessions, reconnect storms.

### Phase 7 — Reporting, dashboards and notifications (≈ 1.5 weeks) ✅ Done
- **Read models** (`daily_attendance_summary`, `member_period_summary`) refreshed by events and jobs; HybridCache with tenant-keyed keys and event invalidation.
- Role dashboards with the exact KPIs: admin (present now, on-time, late, absent, pending review, teams compared), mentor (students present, needing follow-up, own attendance), student (rate vs 80 %, lateness, connected hours).
- Reports with role scope enforced server-side (own / cohort / all). **CSV export** streamed (large ones as a job with an expiring signed link) with columns `member, team, scheduled_start, first_join, counted_lateness_min, connected_min, disconnects, status`. XLSX is deferred.
- **Notification service:** channels in-app, SMS, email; templates for invitation, OTP, schedule change, correction decided, lateness alert, upload failed, daily summary, trial ending; user preferences; delivery log and retries; Arabic/English templates; scheduled summaries in the organization's time zone.
- Tests: reports reconcile with fixtures · mentors never see other cohorts · export size and timeout.

### Phase 8 — World Server and media (≈ 3 weeks, parallel track) ✅ Done
- [x] New host `Cirvo.WorldServer` (SignalR, single-use ticket auth, tenant/workspace groups `t:{tenantId}:w:{workspaceId}`, Redis backplane/presence, sharding by workspace).
- [x] **Frontend contract (AsyncAPI + TypeScript types):** `Docs/contracts/world-server.asyncapi.yaml` and `Docs/contracts/world-server.types.ts`. The client connects with a one-time ticket from `POST /api/v1/realtime/ticket`. Client → hub: `JoinWorkspace(resumeToken?)`, `Move(intent)`, `EnterRoom`, `LeaveRoom`, `SetPresence`, `StartBreak`, `EndBreak`, `RequestGuestAccess`, `Heartbeat`. Hub → client: `Snapshot(diff)`, `PresenceChanged`, `ProximityChanged`, `AccessDenied(roomId, reason)`, `ConnectionLost`, `Reconnected`, `RecordingStateChanged(consentRequired)`, `GuestRequestPending|Approved|Denied`, `Kicked(reason)`, `PolicyChanged(heartbeatSeconds)`, `NotificationReceived`. Automated contract test verifies 1:1 parity between `WorldHub`/`IWorldHubClient` and AsyncAPI.
- [x] **Authoritative movement on a 2D logical grid** (`MovementValidator`, `GridMapSpec`): validates speed, collision/wall tunneling, room bounds and restricted rooms. Rotation and zoom are client-only camera concerns.
- [x] Presence (`Online | Away | InMeeting | …`) lives in Redis (`IPresenceStore`) and is **never written to attendance**; the API only reads it (`GET /api/v1/realtime/workspaces/{workspaceId}/presence`).
- [x] Emits `Joined | Heartbeat | Disconnected | Left` to `IHeartbeatStream`. Integration events (`RoomRulesChangedEvent`, `MembershipChangedEvent`, `AccessLinkRevokedEvent`) defined for shard sync. `AccessDenied(roomId, reason)` for restricted rooms.
- [x] Guest approval flow in real time (`RequestGuestAccess` → `GuestRequestPending`); guests get restricted scope.
- [x] **Media (LiveKit):** `IMediaProvider` (`LiveKitMediaProvider`), short-lived scoped HS256 video grant tokens (`POST /api/v1/realtime/media/token`), signed and idempotent webhooks (`POST /api/v1/webhooks/livekit`), moderation (`POST /api/v1/realtime/media/moderate`).
- [x] **Gate:** ✅ Crafted `Move`, cross-tenant group isolation, flood throttling, reconnect with resume token, LiveKit token/webhook signature tests, and AsyncAPI contract test all green (`Phase8WorldServerAndMediaTests`). *(NBomber load/spike campaign runs in Phase 11.)*

### Phase 9 — Recording and Google Drive (≈ 2 weeks) ✅ Done
- [x] Topology: LiveKit Egress (`ILiveKitEgressClient`) → temporary object storage (`ITempRecordingStorage`) → Hangfire `recordings` upload processor (`RecordingUploadProcessor`) → Google Drive (`HttpGoogleDriveClient`) (ADR-005).
- [x] **Recording is allowed only when** organization policy **and** room flag **and** host permission **and** plan entitlement **and** Drive connection all pass; per-participant consent recorded via `POST /api/v1/recordings/{id}/consent`.
- [x] Drive OAuth (Authorization Code + PKCE, `state` bound to org + member in Redis, `drive.file` scope), refresh token encrypted at rest via PostgreSQL-backed Data Protection (`DataProtectionDriveTokenProtector`), states `Connected → Expired → Connected` and `Disconnected`. Folder `Org / Year / Month`.
- [x] Upload state machine `Queued → Uploading → Uploaded`, `Uploading → Retrying(n ≤ 5) → Failed`, manual retry (`POST /api/v1/recordings/{id}/retry`), **resumable upload URI persisted**, exponential backoff with jitter, idempotency via Drive `appProperties["cirvo_recording_id"]` lookup ⇒ **zero duplicate files**.
- [x] Revoked grant (401) ⇒ `DriveConnection` transitions to `Expired` and Org Admins are alerted via `INotificationService`; 403 quota errors surface `recording.drive_storage_full`. Links are never public; viewing (`GET /api/v1/recordings/{id}/access`) is permission-checked and logged (`RecordingAccessLog`). `RecordingRetentionJob` deletes expired Drive and temp files per policy.
- [x] **Gate:** ✅ Failure-mode tests green (`Phase9RecordingDriveFailureModeTests`: 429 backoff + 5-attempt cap, 403 quota full, 401 revoked → Expired + admin alert, mid-upload network drop resuming from persisted URI, duplicate trigger → zero duplicates).

### Phase 10 — Billing entitlements (≈ 1 week) ✅ Done
- [x] Plans seeded (`PlanSeeder`: Starter $0 · Academy $8 · Institution $14 per seat), **14-day trial without a card**, usage meters: seats, spaces, recording GB, guest minutes (`GET /api/v1/billing/plans`, `GET /api/v1/billing/overview`).
- [x] `IEntitlementService` (`CanAsync`, `GetLimitAsync`, `CheckQuotaAsync`, `GetSnapshotAsync`) wired into workspace creation, bulk invitations, guest minutes, and recording start. Seats = active members including mentors; **warn at 80 %, block new at 100 %, never delete data**.
- [x] Trial or plan expiry ⇒ **read-only mode** (`ExpireTrialsJob`, `Organization.EnterReadOnly()`), never data loss. Downgrade below current usage blocks new additions only, never deletes data. Subscription state machine `Trial → Active|Expired`, `Active → PastDue → Canceled|Active`.
- [x] **Pilot uses manual invoicing** (`ManualBillingProvider`, `POST /api/v1/billing/invoices`, `POST /api/v1/billing/invoices/{id}/pay`). Payment gateway adapter (`IBillingProvider`) plugs in post-pilot.
- [x] **Gate:** ✅ All entitlement, quota, trial-expiry read-only, and subscription state machine tests green (`Phase10BillingEntitlementsTests`); all 124 Release tests passing.

### Phase 11 — Production hardening and launch (≈ 2–3 weeks) 🔴
Everything in sections 7, 8 and 9: security campaign, load/stress/spike/soak, isolation campaign, chaos tests, backups and a **tested restore drill**, IaC, observability and alerts, runbooks, pilot with one or two organizations. Also:
- **Database tuning:** tenant-leading indexes review, `EXPLAIN` of the top queries, **monthly partitioning of `attendance_events` and `audit_logs`**, a read replica for reports.
- **Operations surface:** public status page, maintenance mode (a `503` with `Retry-After` the client understands), tenant lookup and job retry UI for support.
- **Frontend sign-off:** the frontend completes the happy path of every phase against staging and the real origins (CORS, cookie domain, CSP, WebSocket through the production proxy).

#### Coverage check: every domain module has an owner phase

| Module (entities) | Phase |
|---|---|
| Identity (`User`, `UserSession`, `RefreshToken`, `OtpChallenge`, `LoginAttempt`, `Device`) | 2 · `TotpCredential` deferred |
| Tenancy (`Organization`, `OrganizationMember`, policies, `Team`, `TeamMember`, `MentorAssignment`, `Invitation`, `InvitationBatch`) | 3 · `TenantFeatureFlag` 1 |
| Platform (`CompanyRegistrationRequest`, `Role`, `Permission`, `RolePermission`, `PlatformSetting`, `SupportAccessGrant`, `ContactLead`, `SalesLead`, `HelpArticle`) | 3 |
| Platform `WebhookEvent` (LiveKit, Google) | 8, 9 |
| Audit (`AuditLog`) | 3 |
| Workspaces (`Workspace`, `Room`, `RoomAccessRule`, `MapVersion`, `AccessLink`, `AccessLinkUsage`, `GuestIdentity`, `GuestJoinRequest`, `GuestMinuteUsage`) | 4 |
| Scheduling (`ScheduleRule*`, `ScheduledSession`, `Holiday`, `Absence`, `SessionNote`) | 5 |
| Attendance (`AttendanceEvent`, `AttendanceSession`, `ConnectionInterval`, `AttendanceAdjustment`, `CorrectionRequest`, `StudentStanding`) | 6 |
| Reporting (`DailyAttendanceSummary`, `MemberPeriodSummary`, `ReportSchedule`, `ExportJob`) · Notifications (`Notification`, `NotificationDelivery`, `NotificationPreference`) | 7 |
| Recordings (`Recording`, `RecordingConsent`, `RecordingAccessLog`, `DriveConnection`, `UploadAttempt`) | 9 |
| Billing (`Plan`, `PlanFeature`, `Subscription`, `UsageMeter`, `Invoice`, `PaymentMethod`) | 10 (PDF invoices and gateway deferred) |
| Messaging (`Channel`, `ChannelMember`, `Message`) | Deferred (feature flag) |
| Pings (sample slice) | 1 |

---

## 7. Production-ready checklist (release R8 gate)

**Security**
- [ ] OWASP ASVS L2 review signed off; zero open High or Critical findings (internal, ZAP, external pen-test if budget allows).
- [ ] Authorization-matrix test covers **100 %** of endpoints; IDOR sweep on every endpoint family.
- [ ] Secrets only in the secret manager; JWT signing keys rotated by runbook; app DB role has no owner and no `BYPASSRLS`.
- [ ] Argon2id, hashed tokens and codes at rest, encrypted Drive refresh tokens, TLS everywhere, HSTS, strict security headers, CORS allow-list.
- [ ] Rate limits on every public and auth endpoint; CAPTCHA on public registration and contact forms.
- [ ] Dependency and container scans clean (vulnerable-package gate, Trivy, gitleaks, CodeQL).

**Frontend readiness**
- [ ] OpenAPI, TypeScript client and error-code catalogue published for the release; the breaking-change check is green.
- [ ] Mock server and the staging sandbox (one seeded account per role) are available; the frontend has run the happy path of every phase against staging.
- [ ] CORS, cookie domain and CSP verified for the real frontend origins; the WebSocket ticket flow works through the production proxy.
- [ ] The hub matches its AsyncAPI document (contract test); the client handles `429` with `Retry-After` and maintenance `503`.

**Tenancy and data**
- [ ] CI query proves every tenant table has `ENABLE` + `FORCE` RLS and the policy; isolation suite green under PgBouncer concurrency.
- [ ] Audit log append-only and covers every sensitive action; attendance events immutable; adjustments keep originals.
- [ ] Retention jobs (recordings 90 days by default), per-tenant data export and erase tooling.
- [ ] Idempotent SQL migration bundles; expand/contract; **never auto-migrate on startup in production**.

**Reliability and operations**
- [ ] Health checks (live, ready), graceful shutdown, outbox and DLQ monitoring with replay.
- [ ] Automated backups with PITR; **restore drill executed and timed**; RPO ≤ 5 min, RTO ≤ 1 h (API/DB), ≤ 15 min (World Server).
- [ ] Dashboards and alerts: error budget burn, p95 latency, queue depth, job failures, outbox lag, upload failures, expired Drive grants, finalization lag, pending registrations, OTP failure rate.
- [ ] Runbooks: incident response, key rotation, restore, tenant offboarding, stuck recording, SMS provider outage.
- [ ] Rolling or blue/green deploys with a tested rollback; feature flags for staged rollout.

**SLO targets (validated by the load campaign)**

| Area | Target |
|---|---|
| API availability | 99.9 % monthly |
| API latency (non-export) | p95 < 400 ms, p99 < 1 s |
| Login | p95 < 500 ms; OTP SMS delivered p95 < 30 s |
| World Server | join p95 < 2 s; snapshot p95 < 150 ms; tick overrun < 1 % |
| Attendance | events visible < 5 s; finalization within 2 min of window end |
| Recording upload | first-attempt success ≥ 95 %; final ≥ 99 % within 24 h; **0 duplicates** |
| CSV export (10k rows) | < 30 s |

---

## 8. Testing strategy (heavy by design)

| Layer | What | Tooling | Runs |
|---|---|---|---|
| Unit | Domain rules, calculators, validators, handlers with fakes | xUnit v3, FluentAssertions, FsCheck (properties) | every commit |
| Architecture | Layer rules, feature isolation, no EF/ASP.NET in Application | NetArchTest | every commit |
| Integration | Real PostgreSQL 17, PgBouncer, Redis, outbox → consumer, jobs, migrations | Testcontainers | every PR |
| Authorization matrix | Every endpoint × role ⇒ allowed or denied exactly as section 4 | custom harness over the OpenAPI document | every PR |
| Tenant isolation | Cross-tenant read, write and reference attempts on every endpoint; pooled-connection concurrency; **mutation guard** | Testcontainers | every PR, release gate |
| Security | Auth abuse, enumeration, token reuse, IDOR, mass assignment, injection, link and webhook forgery | xUnit + ZAP baseline/full | every PR + nightly |
| Contract | OpenAPI snapshot (breaking change ⇒ fails), the generated TypeScript client compiles, hub matches AsyncAPI, integration-event schemas additive-only | snapshot tests | every PR |
| Failure modes | Google 429/403/401, LiveKit and SMS outages, Redis down, DB failover | WireMock + Testcontainers chaos | nightly, release gate |
| **Load** | Login burst, API mix, heartbeat ingestion, report queries at 1M events | NBomber (k6 fallback, ADR-013) | nightly, release gate |
| **Stress** | Ramp until the breaking point; find the bottleneck | NBomber | weekly, R6 and R8 |
| **Spike** | 6:00 PM mass join (all students in 2 minutes) | NBomber WebSocket | R6, R8 |
| **Soak** | 8–24 h steady load for leaks and job drift | NBomber | before pilot |
| **Capacity and fairness** | 1/2/4 pods; noisy-neighbour tenant must not starve others | NBomber | R8 |
| End-to-end smoke | Register → approve → invite → schedule → join → attendance → report → export | scripted against the compose stack | every merge to `main` |

**Gates by stage:** commit = unit + architecture + format · PR = + integration + authorization + isolation + security + contract · merge to `main` = + Docker smoke · nightly = + ZAP + load + failure modes · release R6/R8 = + stress, spike, soak, capacity.
**Definition of Done for every story:** acceptance criteria met · reviewed · tests above pass · new endpoints in the authorization matrix · errors, logs and metrics in place · docs and runbook updated · no known critical defect.

---

## 9. Docker and delivery

Today only the **dev** stack exists (and has not been smoke-tested yet); the `ci` and `loadtest` profiles are added in Phases 1 and 11.

| Stack | Purpose | Contents |
|---|---|---|
| `deploy/docker-compose.yml` (dev) | One-command local environment (`pwsh deploy/dev-up.ps1`) | Postgres 17, PgBouncer (transaction mode), Redis, Seq, Mailpit, MinIO, LiveKit |
| profile `ci` *(to add, Phase 1)* | Integration and smoke tests | Same services, ephemeral volumes, fixed seeds; the API image built from the Dockerfile |
| profile `loadtest` *(to add, Phase 11)* | Load, stress, spike, soak | The API (and later World Server) with resource limits, plus the NBomber runner |
| Production images | Release artifacts | Chiseled .NET 11 images (non-root, read-only filesystem), SBOM + provenance, Trivy scanned; one image per commit promoted dev → staging → prod |

- **Hangfire server runs inside the API process** (`Hangfire:Server:Enabled`); to scale jobs separately, run more instances of the same image with that flag on and HTTP off.
- **IaC (Terraform):** network, managed PostgreSQL (HA + PITR), managed Redis, container platform, object storage, CDN/WAF, secret manager. Hosting provider and region are decided in Phase 11 at the latest (ADR-014).
- **Environments:** dev, staging (production-like data volume), prod, promoted through GitHub Environments with OIDC; no secrets in the repository.
- **Migrations:** developers use `deploy/migrate.ps1` (needs `dotnet tool install --global dotnet-ef`); CD runs an idempotent SQL bundle as the owner role.

---

## 10. Decision defaults (we build on these unless the product owner changes them)

| Topic | Default |
|---|---|
| Account model | Phone unique globally; one active organization per user |
| Password / OTP | Password ≥ 12 chars; OTP 6 digits, TTL 5 min, 60 s cooldown, 5 attempts |
| Launch market | Egypt: +20, `Africa/Cairo`, USD; two SMS providers shortlisted behind `ISmsSender` |
| Registration review | Platform Super Admin; SMS + email notice; 1 business day SLA |
| Attendance | Grace 10 min · heartbeat 30 s · minimum 80 % · early-join window 15 min · verification window 30 min · reconnect grace 90 s |
| Optional sessions | Do **not** count toward attendance %, reported separately |
| Corrections | Org Admin approves; the mentor recommends only |
| Guests | Organization policy is the floor; a link can only be stricter |
| Recording | Host starts; org policy ∧ room flag ∧ host permission; per-participant consent; Drive per organization; `Org/Year/Month` |
| Retention | Recordings 90 days by default; attendance data archived by a retention job, never hard-deleted ad hoc (second-admin confirmation) |
| Seats and limits | Active members including mentors; warn 80 %, block new 100 %, never delete |
| Payments | Manual invoicing in the pilot; Stripe after |
| Messaging, search | Behind feature flags, after the pilot |
| Concurrency target | Interim 500 concurrent users per World Server shard until measured |

Anything still marked **Open** in [`open-decisions.md`](open-decisions.md) that is not in this table needs an owner answer before its phase starts.

---

## 11. Deferred (explicitly **not** in the pilot)

Messaging and channels · global ⌘K search · payment gateway, dunning, yearly billing and PDF invoices · Google Calendar sync · XLSX export and advanced analytics · custom roles, custom avatars and furniture · two-step verification (design and tables stay ready) · customer-facing outgoing webhooks · AI summaries and transcripts · public-website CMS (a minimal contact-lead endpoint stays).

---

## 12. Risks

| Risk | Mitigation |
|---|---|
| Recording and media complexity | ADR-005 topology fixed; failure-mode tests in Phase 9; long-meeting test before the pilot |
| Misleading metrics | Connected, idle and media time reported separately and labeled honestly |
| Tenant leakage | RLS + filters + isolation suite with a mutation guard, run on every PR |
| Google OAuth verification lead time | Start the consent-screen verification in Phase 3, not Phase 9 |
| SMS cost and abuse | Caps, country allow-list, circuit breaker, per-tenant cost counters |
| DST and time-zone bugs | NodaTime only; dedicated boundary tests |
| Unexpected media cost | Participant-minute and storage metering feeds plan limits |
| Real-time scale unknown | Load campaign in Phase 8 sets the published concurrency target before the pilot |
| Scope creep | Section 11 is closed to the pilot; additions replace something |

---

