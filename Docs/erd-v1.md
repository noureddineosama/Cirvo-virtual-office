# Entity-Relationship Diagram - v1

> **Superseded by the full model:** every entity now exists in code and the complete column-level ERD and SQL schema are generated from it - see [schema/ERD.md](schema/ERD.md) and [schema/schema.sql](schema/schema.sql). This page keeps the high-level overview.

Starting model (SRS section 9 is "a starting model, not the final ERD"; roadmap section 7 lists the tables). Single database, single `AppDbContext`, schema `app`; platform-scope tables in schema `platform`.
Conventions: every tenant table carries `tenant_id` (leading column of every index and key), `created_at`, `updated_at`, `created_by`, `xmin` concurrency token; ids are UUIDv7; timestamps are `timestamptz` (UTC); phones are E.164; money is minor units + ISO currency.
Renders on GitHub (Mermaid). Tenant-scoped tables are marked `[T]`; platform-scope `[P]`; append-only `[A]`.

```mermaid
erDiagram
    ORGANIZATION ||--o{ ORGANIZATION_MEMBER : has
    USER ||--o{ ORGANIZATION_MEMBER : joins
    ORGANIZATION ||--o{ TEAM : has
    TEAM ||--o{ TEAM_MEMBER : has
    TEAM ||--o{ MENTOR_ASSIGNMENT : "assigned to"
    ORGANIZATION ||--o{ INVITATION : issues
    INVITATION_BATCH ||--o{ INVITATION : groups
    ORGANIZATION ||--|| ORGANIZATION_POLICY : configures
    ORGANIZATION ||--o{ ATTENDANCE_POLICY : "versions of"
    COMPANY_REGISTRATION_REQUEST ||--o| ORGANIZATION : "approval creates"

    USER ||--o{ SESSION : has
    USER ||--o{ OTP_CHALLENGE : requests
    USER ||--o{ LOGIN_ATTEMPT : records

    ORGANIZATION ||--o{ WORKSPACE : owns
    WORKSPACE ||--o{ ROOM : contains
    ROOM ||--|| ROOM_ACCESS_RULE : governed_by
    WORKSPACE ||--o{ MAP_VERSION : versions
    WORKSPACE ||--o{ ACCESS_LINK : exposes
    ACCESS_LINK ||--o{ ACCESS_LINK_USAGE : logs
    ACCESS_LINK ||--o{ GUEST_IDENTITY : admits

    ORGANIZATION ||--o{ SCHEDULE_RULE : defines
    SCHEDULE_RULE ||--o{ SCHEDULED_SESSION : materializes
    ORGANIZATION ||--o{ HOLIDAY : observes
    SCHEDULED_SESSION ||--o{ ATTENDANCE_SESSION : "per member"
    ORGANIZATION_MEMBER ||--o{ ATTENDANCE_SESSION : attends
    ATTENDANCE_SESSION ||--o{ ATTENDANCE_EVENT : "append-only"
    ATTENDANCE_SESSION ||--o{ CONNECTION_INTERVAL : folds
    ATTENDANCE_SESSION ||--o{ ATTENDANCE_ADJUSTMENT : corrected_by
    ATTENDANCE_SESSION ||--o{ CORRECTION_REQUEST : disputed_by

    SCHEDULED_SESSION ||--o{ RECORDING : produces
    RECORDING ||--o{ RECORDING_CONSENT : requires
    RECORDING ||--o{ UPLOAD_ATTEMPT : retries
    ORGANIZATION ||--o| DRIVE_CONNECTION : links

    ORGANIZATION ||--o| SUBSCRIPTION : subscribes
    PLAN ||--o{ SUBSCRIPTION : priced_by
    PLAN ||--o{ PLAN_FEATURE : entitles
    SUBSCRIPTION ||--o{ INVOICE : bills
    ORGANIZATION ||--o{ USAGE_METER : measures

    ORGANIZATION ||--o{ AUDIT_LOG : records
    ORGANIZATION ||--o{ NOTIFICATION : sends
    USER ||--o{ NOTIFICATION_PREFERENCE : sets
    ORGANIZATION ||--o{ REPORT_SCHEDULE : emails
```

## Tables by area
| Area | Table | Scope | Key columns / notes |
|---|---|---|---|
| Identity | `users` | P | `id`, `phone_e164` (unique, global - ADR-007), `password_hash` (Argon2id), `status` (Invited/Active/Disabled), `verified_at`, `terms_version`, `privacy_version` |
| Identity | `sessions` / `refresh_tokens` | P | token hash, family id, device, `revoked_at`, `expires_at` |
| Identity | `otp_challenges`, `login_attempts` | P | code hash, TTL, attempts, `purpose`; retention 30 days |
| Tenancy | `organizations` | P | `status` (PendingApproval/Trial/Active/Rejected/Suspended), timezone (IANA), language, week start |
| Tenancy | `organization_members` | T | user id, role, status (InvitePending/Active/Suspended/Removed) |
| Tenancy | `roles`, `permissions`, `role_permissions` | P (seeded) | permission catalogue and matrix (roadmap section 6.2) |
| Tenancy | `teams`, `team_members`, `mentor_assignments` | T | a student belongs to one cohort with a mentor |
| Tenancy | `invitations`, `invitation_batches` | T | token hash, phone, team, role, state Pending/Accepted/Expired/Revoked |
| Tenancy | `organization_policies` | T | guest approval, default role, week start, language |
| Tenancy | `attendance_policies` | T | versioned: tz, grace (10), heartbeat seconds (30), min attendance % (80), verification window, disconnect grace, idle/breaks/alerts |
| Onboarding | `company_registration_requests` | P | company, applicant, phone, password hash, student-count band, terms version, status, reviewer, rejection reason |
| Workspaces | `workspaces`, `rooms`, `room_access_rules`, `maps`, `map_versions` | T | visibility, guests allowed, mic/camera/screen/recording flags, map JSON + version |
| Workspaces | `access_links`, `access_link_usages`, `guest_identities`, `guest_minute_usage` | T | token hash only, type, expiry, cap, host approval, statuses derived (Active/Used/Expired/Revoked) |
| Scheduling | `schedule_rules` (+ versions), `scheduled_sessions`, `holidays`, `absences` | T | sessions store UTC start/end and a **policy snapshot** |
| Attendance | `attendance_events` | T, A | partitioned monthly; dedupe key; server timestamp authoritative |
| Attendance | `attendance_sessions`, `connection_intervals`, `attendance_adjustments`, `correction_requests` | T | status, counted lateness, `is_final`, `finalizes_at` |
| Recordings | `recordings`, `recording_consents`, `upload_attempts`, `drive_connections`, `recording_access_logs` | T | state machine (roadmap section 6.3); Drive tokens encrypted |
| Billing | `plans`, `plan_features` | P | catalogue |
| Billing | `subscriptions`, `invoices`, `usage_meters`, `payment_methods`, `sales_leads` | T | provider tokens only; meters: seats, spaces, storage GB, guest minutes |
| Audit | `audit_logs` | T, A | partitioned; app role has INSERT/SELECT only |
| Notifications | `notifications`, `notification_preferences`, `notification_deliveries` | T | channels in-app/SMS/email; 90-day delivery log |
| Reporting | `daily_summaries`, `member_period_summaries`, `export_jobs`, `report_schedules` | T | read models, refreshed by jobs/events |
| Platform | `contact_leads`, `help_articles`, `idempotency_keys` | P | |
| Messaging | `wolverine_*` (schema `messaging`) | none | Wolverine-managed; excluded from RLS (ADR-006) |

## Open modelling questions (tracked in `open-decisions.md`)
- Seat definition and plan caps (D-20), verified-join definition (D-10), correction approver (D-12), Drive folder depth (D-19).

## Next steps
Convert each area into EF configurations as its phase starts; every new tenant table needs an RLS migration (`ENABLE` + `FORCE` + policy) and an entry in the isolation suite.
