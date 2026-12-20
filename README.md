# Cirvo — Virtual Office SaaS Backend

> **A secure, multi-tenant, production-grade .NET 11 backend for virtual offices where attendance is the product:** recurring DST-safe schedules, verified real-time presence, deterministic attendance calculation, corrections, role-scoped dashboards, LiveKit media, Google Drive resumable recordings, and plan-based billing entitlements.

[![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL 17](https://img.shields.io/badge/PostgreSQL-17%20RLS-336791?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Redis 7](https://img.shields.io/badge/Redis-7-DC382D?logo=redis&logoColor=white)](https://redis.io/)
[![SignalR](https://img.shields.io/badge/SignalR-World%20Server-0078D4)](https://learn.microsoft.com/aspnet/core/signalr/)
[![OpenAPI 3.0](https://img.shields.io/badge/OpenAPI-3.0%20%2B%20Scalar-85EA2D?logo=openapiinitiative&logoColor=black)](#api-surface--contracts)
[![Tests](https://img.shields.io/badge/Tests-124%2F124%20Passing-brightgreen)](#testing--verification)

---

## Table of Contents

1. [System Architecture](#1-system-architecture)
2. [Clean Architecture & CQRS Pipeline](#2-clean-architecture--cqrs-pipeline)
3. [Multi-Tenancy & Row-Level Security (RLS)](#3-multi-tenancy--row-level-security-rls)
4. [Real-Time World Server & Attendance Pipeline](#4-real-time-world-server--attendance-pipeline)
5. [Recording & Google Drive Upload State Machine](#5-recording--google-drive-upload-state-machine)
6. [Billing & Entitlements Lifecycle](#6-billing--entitlements-lifecycle)
7. [Technology Stack](#7-technology-stack)
8. [Implemented Phases (1–10) & API Surface](#8-implemented-phases-110--api-surface)
9. [Quick Start (Local Development)](#9-quick-start-local-development)
10. [Postman Collection & Automated Runner](#10-postman-collection--automated-runner)
11. [Testing & Verification](#11-testing--verification)
12. [Documentation & ADRs](#12-documentation--adrs)

---

## 1. System Architecture

Cirvo splits HTTP business workflows (`Cirvo.Api`) from high-frequency real-time 2D spatial movement and presence (`Cirvo.WorldServer`), unified over PostgreSQL 17 (forced RLS), Redis 7 (cache, presence, streams, rate limits, tickets), Wolverine (transactional outbox/inbox), Hangfire (background jobs), LiveKit (WebRTC media & egress), and per-organization Google Drive.

```mermaid
flowchart LR
    SPA["Frontend SPA / Client"]
    WSClient["World Client (SignalR)"]

    subgraph Hosts["Application Hosts (.NET 11)"]
        API["Cirvo.Api\nREST /api/v1 · OpenAPI 3.0\nHangfire Server · Wolverine"]
        World["Cirvo.WorldServer\nSignalR /hubs/world\nAuthoritative 2D Grid"]
    end

    subgraph Data["Core Data & Messaging"]
        PG[("PostgreSQL 17\n72 Tables · Forced RLS\nOutbox · Data Protection")]
        Redis[("Redis 7\nHybridCache L2 · Presence\nStreams · Tickets · Rate Limits")]
    end

    subgraph External["External Integrations"]
        LiveKit["LiveKit\nMedia & Room Egress"]
        Drive["Google Drive v3\nResumable Upload (PKCE)"]
        SMS["SMS / Email\nGuarded + Circuit Breaker"]
    end

    SPA -->|HTTPS + JWT + HttpOnly Cookie| API
    SPA -->|1. POST /realtime/ticket| API
    WSClient -->|2. WSS ?ticket=one-time| World

    API --> PG
    API --> Redis
    World -->|Presence & Heartbeat Stream| Redis
    API -->|Scoped Video Grants & Webhooks| LiveKit
    LiveKit -->|Egress Output| API
    API -->|Resumable Upload + appProperties| Drive
    API --> SMS
```

---

## 2. Clean Architecture & CQRS Pipeline

Dependency direction is strictly enforced by automated **NetArchTest** rules (`ArchitectureTests`):
- **`Cirvo.Domain`**: Pure aggregates, entities, strongly-typed IDs, value objects, domain services (`AttendanceCalculator`, `MovementValidator`), `Result<T>`, and `ErrorCodes`. Zero external or framework dependencies.
- **`Cirvo.Application`**: Vertical-slice CQRS features (`Features/<Module>/<UseCase>`), FluentValidation validators, pipeline behaviors, and narrow port interfaces (`I*Store`, `IEntitlementService`, `IMediaProvider`, `IGoogleDriveClient`, etc.). Features never depend on other features.
- **`Cirvo.Infrastructure`**: EF Core 11 (`AppDbContext` + `PlatformDbContext`), RLS transaction interceptor, Redis adapters, Wolverine outbox/inbox, Hangfire jobs, Argon2id, LiveKit, Google Drive v3, and Data Protection key ring.
- **`Cirvo.Api` & `Cirvo.WorldServer`**: Thin hosts that delegate exclusively through `ISender` or `WorkspaceShardManager`. Only the composition root references `Cirvo.Infrastructure`.

```mermaid
flowchart TD
    Req["HTTP Request / Command / Query"] --> Log["1. Logging & Correlation Behavior"]
    Log --> Tenant["2. TenantResolutionBehavior\n(Fail-closed from JWT org_id)"]
    Tenant --> Authz["3. AuthorizationBehavior\n(Server-resolved RBAC Permissions)"]
    Authz --> Feat["4. FeatureGateBehavior\n(Tenant Feature Flags)"]
    Feat --> Val["5. ValidationBehavior\n(FluentValidation)"]
    Val --> Idem["6. IdempotencyBehavior\n(Idempotency-Key on POSTs)"]
    Idem --> Cache["7. CachingBehavior\n(HybridCache, Tenant-Keyed)"]
    Cache --> Tx["8. TransactionBehavior\n(Unit of Work + SET LOCAL app.tenant_id)"]
    Tx --> Handler["Use Case Handler (Application)"]
    Handler --> Domain["Domain Aggregates & Pure Services"]
```

---

## 3. Multi-Tenancy & Row-Level Security (RLS)

Cirvo uses the **Shared Database, Shared Schema Pool Model** ([ADR-002](Docs/adr/ADR-002-multi-tenancy.md)) with defense-in-depth across 5 layers so no single bug can leak cross-tenant data:

```mermaid
sequenceDiagram
    participant Client
    participant API as Cirvo.Api (JWT + Middleware)
    participant Behavior as TenantResolutionBehavior
    participant EF as AppDbContext + Interceptors
    participant PG as PostgreSQL 17 (Forced RLS)

    Client->>API: Request with Bearer JWT (org_id claim)
    API->>Behavior: Extract TenantId (never from body/unvalidated header)
    Behavior->>EF: Set scoped TenantContext
    EF->>PG: BEGIN; SELECT set_config('app.tenant_id', '<uuid>', true);
    Note over EF,PG: Global EF Query Filter + TenantInterceptor mutation guard
    PG-->>EF: Forced RLS Policy filters all 52 tenant tables
    EF-->>API: Tenant-isolated Result<T>
    API-->>Client: HTTP Response (RFC 9457 ProblemDetails on error)
```

- **Database role:** Connects as low-privilege `cirvo_app` (no owner, no `BYPASSRLS`).
- **Schema:** Composite keys and foreign keys between tenant tables include `tenant_id`; every tenant table references `organizations(id)`.
- **Beyond PostgreSQL:** Redis keys prefixed `t:{tenantId}:...`, SignalR groups `t:{tenantId}:w:{workspaceId}`, per-organization Google Drive OAuth credentials, and per-tenant rate limits.
- **Proof:** Verified by `Cirvo.TenantIsolationTests` (15/15 passing against real PostgreSQL 17 in Docker).

---

## 4. Real-Time World Server & Attendance Pipeline

Avatar movement never touches the core HTTP API ([ADR-004](Docs/adr/ADR-004-world-server.md)). Presence lives exclusively in Redis and is **never** written to attendance; verified heartbeats flow through Redis Streams into a batch consumer that folds them into merged `ConnectionInterval` rows.

```mermaid
sequenceDiagram
    participant Client
    participant API as Cirvo.Api
    participant Redis as Redis 7
    participant World as Cirvo.WorldServer (/hubs/world)
    participant Worker as HeartbeatBatchConsumerJob
    participant PG as PostgreSQL 17

    Client->>API: POST /api/v1/realtime/ticket
    API->>Redis: SET cirvo:rt:ticket:<token> (60s TTL)
    API-->>Client: { ticket, hubUrl: "/hubs/world" }

    Client->>World: Connect WSS /hubs/world?ticket=<token>
    World->>Redis: GETDEL cirvo:rt:ticket:<token> (atomic single-use)
    World->>World: Join SignalR group t:{tenant}:w:{workspace}

    Client->>World: Move(targetX, targetY)
    World->>World: MovementValidator (bounds, speed, walls, restricted rooms)
    World-->>Client: Snapshot(diff) + ProximityChanged

    Client->>World: Heartbeat()
    World->>Redis: XADD cirvo:attendance:heartbeats (Joined|Heartbeat|Left)
    Worker->>Redis: XREAD batch (up to 200)
    Worker->>PG: Fold into merged ConnectionIntervals (90s reconnect grace)
```

---

## 5. Recording & Google Drive Upload State Machine

Recordings are decoupled from Google Drive availability ([ADR-005](Docs/adr/ADR-005-recording-topology.md)). Recording starts only when `OrgPolicy ∧ RoomFlag ∧ HostPermission ∧ PlanEntitlement ∧ DriveConnected` all pass.

```mermaid
stateDiagram-v2
    [*] --> Recording : StartRecording (LiveKit Egress)
    Recording --> Finalizing : StopRecording
    Finalizing --> Queued : Temp Object Stored
    Queued --> Uploading : RecordingUploadProcessor
    Uploading --> Uploaded : Drive v3 200 OK (Delete Temp File)
    Uploading --> Retrying : 429 / 5xx / Network Drop\n(Persist UploadSessionUri, Backoff + Jitter)
    Retrying --> Uploading : Scheduled Retry (n <= 5)
    Retrying --> Failed : Max 5 Attempts Exhausted
    Uploading --> Failed : 401 Revoked (Drive -> Expired + Alert Admins)\nor 403 Quota Full
    Failed --> Queued : Manual Retry (Admin)
    Uploaded --> Deleted : Retention Job (90d) or Manual Delete
```

- **Zero Duplicates:** Before uploading, `HttpGoogleDriveClient` queries Drive `appProperties["cirvo_recording_id"]` so duplicate triggers never create duplicate files.
- **Resumable Uploads:** Persists `UploadSessionUri` so mid-upload network drops resume without restarting.
- **Security:** PKCE + `state`-bound OAuth (`drive.file` scope), refresh tokens encrypted at rest via PostgreSQL-backed ASP.NET Data Protection, and every view logged in `RecordingAccessLog`.

---

## 6. Billing & Entitlements Lifecycle

Plans (**Starter \$0**, **Academy \$8**, **Institution \$14** per seat) include a **14-day cardless trial** and 4 usage meters (`Seats`, `Spaces`, `RecordingStorageGb`, `GuestMinutes`) enforced via `IEntitlementService` ([ADR-011](Docs/adr/ADR-011-seat-counting.md)).

```mermaid
stateDiagram-v2
    [*] --> Trial : 14-Day Trial (No Card)
    Trial --> Active : Activate / Pilot Invoice Paid
    Trial --> Expired : Trial Ends (ExpireTrialsJob -> Org ReadOnly)
    Active --> PastDue : Payment Overdue (Grace Period)
    PastDue --> Active : Invoice Settled
    PastDue --> Canceled : Grace Expired (Org ReadOnly)
    Active --> Canceled : Admin Cancels (Org ReadOnly)
```

- **Enforcement:** Warn at **80%** utilization, hard-block new writes at **100%** (`billing.plan_limit_reached`), transition to **Read-Only** on expiry (`org.read_only`) — **never delete customer data**.

---

## 7. Technology Stack

| Concern | Technology |
|---|---|
| **Runtime & Web** | .NET 11 · ASP.NET Core Controllers · SignalR · Asp.Versioning · OpenAPI 3.0 + Scalar |
| **Database** | PostgreSQL 17 · EF Core 11 + Npgsql · Forced Row-Level Security (RLS) · PgBouncer |
| **Caching & Real-Time** | Redis 7 (`StackExchange.Redis`) · HybridCache · Redis Streams · Sliding-Window Rate Limiter |
| **Messaging & Jobs** | WolverineFx (Transactional Outbox/Inbox) · Hangfire on PostgreSQL |
| **Security & Auth** | JWT (10 min access) · Rotating `HttpOnly` Refresh Cookies · Argon2id + Pepper · LibPhoneNumber (E.164) · PostgreSQL Data Protection Key Ring |
| **Time & Validation** | NodaTime (DST-safe TZDB) · FluentValidation |
| **Media & Storage** | LiveKit (Scoped HS256 Video Grants, Egress, Signed Webhooks) · Google Drive REST v3 (PKCE OAuth + Resumable Upload) |
| **Observability** | Serilog · OpenTelemetry (OTLP) · Health Checks (`/health/live`, `/health/ready`) |
| **Testing** | xUnit v3 · FluentAssertions · NSubstitute · NetArchTest · Testcontainers (PostgreSQL 17 & Redis 7) |

---

## 8. Implemented Phases (1–10) & API Surface

All **10 functional pilot phases** are complete across **19 API controllers (140 endpoints)** and `Cirvo.WorldServer`:

| Phase | Module / Scope | Key Controllers / Hosts | Status |
|---|---|---|---|
| **1** | Foundation, Clean Arch, RLS, Outbox, Data Protection, OpenAPI | `PingsController` | ✅ Done |
| **2** | Identity, Argon2id, OTP, Rotating Refresh Cookies, Sessions | `AuthController` | ✅ Done |
| **3** | Multi-Tenancy, RBAC, Onboarding, Bulk Invites, Teams, Audit | `MeController`, `PublicController`, `PlatformController`, `OrganizationController`, `MembersController`, `TeamsController`, `AuditController` | ✅ Done |
| **4** | Workspaces, Rooms, Map Versions, 4 Access Link Types, Guests | `WorkspacesController`, `AccessLinksController` | ✅ Done |
| **5** | DST-Safe Recurring Schedules, Materialization, Holidays, Absences | `SchedulingController` | ✅ Done |
| **6** | Pure Deterministic Attendance Engine, Adjustments, Corrections, Standings | `AttendanceController` | ✅ Done |
| **7** | Role Dashboards, Streamed/Async CSV Exports, EN/AR Notifications | `ReportsController`, `NotificationsController` | ✅ Done |
| **8** | World Server (SignalR), 2D Authoritative Grid, LiveKit Media & Webhooks | `RealtimeController`, `WebhooksController`, **`Cirvo.WorldServer`** | ✅ Done |
| **9** | Recordings, Consent, Google Drive PKCE OAuth, Resumable Upload & Retention | `RecordingsController` | ✅ Done |
| **10** | Plans, 14-Day Trial, `IEntitlementService` Enforcement, Pilot Manual Invoicing | `BillingController` | ✅ Done |
| **11** | Production Hardening & Launch (IaC, Load/Soak, Partitioning, Restore Drill) | *Deferred post-demo* | 🔜 Next |

### Frontend Contracts
- **OpenAPI 3.0:** `GET /openapi/v1.json` (interactive UI at `/scalar` in non-production)
- **World Server AsyncAPI 3.0:** [Docs/contracts/world-server.asyncapi.yaml](Docs/contracts/world-server.asyncapi.yaml)
- **World Server TypeScript Types:** [Docs/contracts/world-server.types.ts](Docs/contracts/world-server.types.ts)

---

## 9. Quick Start (Local Development)

### Prerequisites
- [.NET 11 SDK](https://dotnet.microsoft.com/) (pinned in `global.json`)
- Docker Desktop (for PostgreSQL 17 + Redis 7)

### 1. Start PostgreSQL 17 & Redis 7
```powershell
docker run -d --name cirvo-postgres -e POSTGRES_DB=cirvo -e POSTGRES_USER=cirvo_owner -e POSTGRES_PASSWORD=cirvo_owner_dev -p 5433:5432 postgres:17
docker run -d --name cirvo-redis -p 6379:6379 redis:7
```

### 2. Run `Cirvo.Api` (Port 5000)
```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://localhost:5000"
$env:ConnectionStrings__Postgres="Host=localhost;Port=5433;Database=cirvo;Username=cirvo_owner;Password=cirvo_owner_dev"
$env:ConnectionStrings__Redis="localhost:6379,abortConnect=false"
$env:Auth__SigningKey="cirvo-local-dev-jwt-signing-key-at-least-32-bytes-long!"
$env:Auth__Pepper="cirvo-local-dev-argon2-pepper-secret-32-bytes!"
$env:Cors__AllowedOrigins__0="http://localhost:3000"

dotnet run --project src/Cirvo.Api/Cirvo.Api.csproj --no-launch-profile
```

### 3. Run `Cirvo.WorldServer` (Port 5200)
```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ASPNETCORE_URLS="http://localhost:5200"
$env:ConnectionStrings__Redis="localhost:6379,abortConnect=false"

dotnet run --project src/Cirvo.WorldServer/Cirvo.WorldServer.csproj --no-launch-profile
```

Open Scalar docs at **`http://localhost:5000/scalar`**.

---

## 10. Postman Collection & Automated Runner

A **single self-contained Postman v2.1 collection** covering all **140 endpoints across 13 folders** (with 42 embedded collection variables, auto `Idempotency-Key`, auto `X-Correlation-Id`, and global SLO/RFC 9457 test assertions) is included:

- **One-file Postman Collection:** [`Docs/postman/Cirvo.postman_collection.json`](Docs/postman/Cirvo.postman_collection.json)
- **CLI Collection Runner:** [`Docs/postman/run-collection.ps1`](Docs/postman/run-collection.ps1)

```powershell
# Run all 140 endpoints via Newman (auto-falls back to native PowerShell if Newman isn't installed)
pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000

# Run a single module folder
pwsh Docs/postman/run-collection.ps1 -BaseUrl http://localhost:5000 -Folder "12. Billing & Entitlements"
```

---

## 11. Testing & Verification

```powershell
# Build Release (0 warnings, warnings-as-errors)
dotnet build Cirvo.slnx -c Release

# Verify formatting
dotnet format Cirvo.slnx --verify-no-changes

# Run full test suite (Unit, Architecture, Security, Tenant Isolation RLS, Integration & Auth Matrix)
dotnet test Cirvo.slnx -c Release
```

| Test Project | Scope | Status |
|---|---|---|
| `Cirvo.Tests` | Domain calculators, 2D movement validator, Drive failure modes (429/403/401/resume/dedupe), Billing entitlements, AsyncAPI ↔ Hub contract, NetArchTest layer rules, Error catalogue EN/AR parity | **73 / 73 passing** |
| `Cirvo.SecurityTests` | Startup configuration security & fail-fast secret validation | **2 / 2 passing** |
| `Cirvo.TenantIsolationTests` | Forced RLS on all 52 tenant tables, cross-tenant read/write/FK isolation, pooled concurrency, mutation guards (Docker PostgreSQL 17) | **15 / 15 passing** |
| `Cirvo.IntegrationTests` | End-to-end API flows, Wolverine outbox, Data Protection key ring, OpenAPI 3.0 contract, **100% Authorization Matrix** (Docker PostgreSQL 17 + Redis 7) | **34 / 34 passing** |
| **Total** | | **124 / 124 passing** |

---

## 12. Documentation & ADRs

- **Backend Roadmap:** [`Docs/BACKEND_ROADMAP.md`](Docs/BACKEND_ROADMAP.md)
- **API Conventions:** [`Docs/api-conventions.md`](Docs/api-conventions.md)
- **Database ERD:** [`Docs/schema/ERD.md`](Docs/schema/ERD.md)
- **Threat Model:** [`Docs/threat-model.md`](Docs/threat-model.md)
- **Architecture Decision Records:** [`Docs/adr/README.md`](Docs/adr/README.md) (ADR-001 through ADR-014)
- **Contributing Guide:** [`CONTRIBUTING.md`](CONTRIBUTING.md)
