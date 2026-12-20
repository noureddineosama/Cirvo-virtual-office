# Full ERD and schema reference

> **Generated** from the EF Core model by `tools/Cirvo.SchemaTool` (`dotnet run --project tools/Cirvo.SchemaTool`). Do not edit by hand; change the entities in `src/Cirvo.Domain` or the mappings in `src/Cirvo.Infrastructure/Persistence/Configurations` and regenerate.
> Companion: [schema.sql](schema.sql) (CREATE script + row-level security).

**72 tables** in 13 modules. Conventions: UUIDv7 ids; `timestamptz` (UTC); enums as text; `*_json` columns are `jsonb`; money in minor units; phones E.164.
**Every tenant table also has `tenant_id → organizations(id)`** (added by the migration, listed at the end of [schema.sql](schema.sql); omitted from the diagrams to keep them readable).

Tenant tables (**T**) have the composite key `(tenant_id, id)`, composite foreign keys `(tenant_id, x_id)` and forced row-level security; platform tables (**P**) have a single-column key. Aggregate roots also carry the `xmin` concurrency token.

## Table catalogue

| Module | Table | Scope | Columns | Foreign keys | Indexes (unique) |
|---|---|---|---|---|---|
| Attendance | `attendance_adjustments` | T | 11 | 3 | 3 (0) |
| Attendance | `attendance_events` | T | 10 | 2 | 2 (0) |
| Attendance | `attendance_sessions` | T | 25 | 2 | 3 (1) |
| Attendance | `connection_intervals` | T | 11 | 1 | 1 (0) |
| Attendance | `correction_requests` | T | 16 | 3 | 4 (0) |
| Attendance | `student_standings` | T | 13 | 2 | 2 (1) |
| Audit | `audit_logs` | T | 14 | 1 | 3 (0) |
| Billing | `invoices` | T | 17 | 1 | 2 (1) |
| Billing | `payment_events` | P | 9 | 1 | 2 (1) |
| Billing | `payment_methods` | T | 13 | 0 | 1 (0) |
| Billing | `plan_features` | P | 10 | 1 | 1 (1) |
| Billing | `plans` | P | 13 | 0 | 1 (1) |
| Billing | `subscriptions` | T | 19 | 1 | 3 (1) |
| Billing | `usage_meters` | T | 11 | 0 | 1 (1) |
| Identity | `devices` | P | 6 | 1 | 2 (0) |
| Identity | `login_attempts` | P | 7 | 1 | 3 (0) |
| Identity | `otp_challenges` | P | 13 | 2 | 3 (0) |
| Identity | `refresh_tokens` | P | 9 | 1 | 3 (1) |
| Identity | `totp_credentials` | P | 9 | 1 | 1 (1) |
| Identity | `user_sessions` | P | 12 | 3 | 3 (0) |
| Identity | `users` | P | 18 | 0 | 1 (1) |
| Messaging | `channel_members` | T | 9 | 2 | 2 (1) |
| Messaging | `channels` | T | 11 | 1 | 1 (0) |
| Messaging | `messages` | T | 8 | 2 | 2 (0) |
| Notifications | `notification_deliveries` | T | 18 | 1 | 2 (0) |
| Notifications | `notification_preferences` | T | 11 | 1 | 2 (1) |
| Notifications | `notifications` | T | 12 | 1 | 2 (0) |
| Pings | `ping_records` | T | 8 | 0 | 0 (0) |
| Platform | `company_registration_requests` | P | 19 | 2 | 4 (0) |
| Platform | `contact_leads` | P | 12 | 0 | 1 (0) |
| Platform | `help_articles` | P | 12 | 0 | 1 (1) |
| Platform | `permissions` | P | 7 | 0 | 1 (1) |
| Platform | `platform_settings` | P | 7 | 0 | 1 (1) |
| Platform | `role_permissions` | P | 2 | 2 | 1 (0) |
| Platform | `roles` | P | 8 | 0 | 1 (1) |
| Platform | `sales_leads` | P | 11 | 1 | 1 (0) |
| Platform | `support_access_grants` | P | 11 | 2 | 2 (0) |
| Recordings | `drive_connections` | T | 17 | 1 | 2 (1) |
| Recordings | `recording_access_logs` | T | 7 | 2 | 2 (0) |
| Recordings | `recording_consents` | T | 8 | 3 | 3 (0) |
| Recordings | `recordings` | T | 30 | 4 | 6 (0) |
| Recordings | `upload_attempts` | T | 9 | 1 | 1 (1) |
| Reporting | `daily_attendance_summaries` | T | 16 | 1 | 2 (0) |
| Reporting | `export_jobs` | T | 15 | 1 | 2 (0) |
| Reporting | `member_period_summaries` | T | 16 | 1 | 1 (1) |
| Reporting | `report_schedules` | T | 12 | 0 | 1 (0) |
| Scheduling | `absences` | T | 12 | 2 | 2 (0) |
| Scheduling | `holidays` | T | 9 | 1 | 2 (0) |
| Scheduling | `schedule_rule_members` | T | 8 | 2 | 2 (1) |
| Scheduling | `schedule_rule_versions` | T | 15 | 1 | 1 (1) |
| Scheduling | `schedule_rules` | T | 15 | 4 | 4 (0) |
| Scheduling | `scheduled_sessions` | T | 24 | 5 | 7 (0) |
| Scheduling | `session_notes` | T | 9 | 2 | 2 (0) |
| Tenancy | `attendance_policies` | T | 18 | 0 | 1 (1) |
| Tenancy | `invitation_batches` | T | 11 | 3 | 3 (0) |
| Tenancy | `invitations` | T | 20 | 5 | 7 (2) |
| Tenancy | `mentor_assignments` | T | 10 | 2 | 2 (0) |
| Tenancy | `organization_members` | T | 15 | 3 | 4 (2) |
| Tenancy | `organization_policies` | T | 14 | 1 | 2 (1) |
| Tenancy | `organizations` | P | 20 | 0 | 1 (1) |
| Tenancy | `team_members` | T | 10 | 2 | 2 (1) |
| Tenancy | `teams` | T | 10 | 0 | 1 (1) |
| Tenancy | `tenant_feature_flags` | T | 8 | 0 | 1 (1) |
| Workspaces | `access_link_usages` | T | 9 | 3 | 3 (0) |
| Workspaces | `access_links` | T | 25 | 5 | 7 (1) |
| Workspaces | `guest_identities` | T | 9 | 1 | 1 (0) |
| Workspaces | `guest_join_requests` | T | 13 | 4 | 5 (0) |
| Workspaces | `guest_minute_usages` | T | 8 | 0 | 1 (1) |
| Workspaces | `map_versions` | T | 14 | 2 | 2 (1) |
| Workspaces | `room_access_rules` | T | 13 | 1 | 1 (1) |
| Workspaces | `rooms` | T | 14 | 1 | 1 (1) |
| Workspaces | `workspaces` | T | 12 | 1 | 2 (1) |

## Attendance

```mermaid
erDiagram
    attendance_adjustments {
        uuid tenant_id PK,FK
        uuid id PK
        uuid adjusted_by_member_id FK
        jsonb after_json
        uuid attendance_session_id FK
        jsonb before_json
        uuid correction_request_id FK
        timestamptz created_at
        varchar_40 new_status
        varchar_40 previous_status
        varchar_1000 reason
    }
    attendance_events {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz client_reported_at
        varchar_256 connection_id
        uuid member_id FK
        timestamptz occurred_at
        jsonb payload_json
        uuid scheduled_session_id FK
        varchar_256 source
        varchar_40 type
    }
    attendance_sessions {
        uuid tenant_id PK,FK
        uuid id PK
        int audio_seconds
        int break_seconds
        int connected_seconds
        int counted_lateness_seconds
        timestamptz created_at
        uuid created_by
        int disconnect_count
        int disconnected_seconds
        timestamptz finalized_at
        timestamptz finalizes_at
        timestamptz first_verified_join_at
        int idle_seconds
        bool is_final
        timestamptz last_left_at
        int left_early_seconds
        uuid member_id FK
        int raw_lateness_seconds
        uuid scheduled_session_id FK
        varchar_40 status
        timestamptz updated_at
        uuid updated_by
        int video_seconds
        xid xmin
    }
    connection_intervals {
        uuid tenant_id PK,FK
        uuid id PK
        uuid attendance_session_id FK
        varchar_256 connection_id
        timestamptz created_at
        uuid created_by
        timestamptz ended_at
        varchar_40 kind
        timestamptz started_at
        timestamptz updated_at
        uuid updated_by
    }
    correction_requests {
        uuid tenant_id PK,FK
        uuid id PK
        uuid attendance_session_id FK
        timestamptz created_at
        uuid created_by
        varchar_40 current_status
        varchar_1000 reason
        varchar_40 requested_status
        uuid requester_member_id FK
        varchar_1000 review_note
        timestamptz reviewed_at
        uuid reviewed_by_member_id FK
        varchar_40 state
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    student_standings {
        uuid tenant_id PK,FK
        uuid id PK
        numeric_18_3 attendance_percent
        timestamptz computed_at
        timestamptz created_at
        uuid created_by
        uuid member_id FK
        varchar_40 period
        date period_start
        varchar_40 standing
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
    }
    organization_members ||--o{ attendance_adjustments : "adjusted_by_member_id"
    attendance_sessions ||--o{ attendance_adjustments : "attendance_session_id"
    correction_requests |o--o{ attendance_adjustments : "correction_request_id"
    organization_members ||--o{ attendance_events : "member_id"
    scheduled_sessions ||--o{ attendance_events : "scheduled_session_id"
    organization_members ||--o{ attendance_sessions : "member_id"
    scheduled_sessions ||--o{ attendance_sessions : "scheduled_session_id"
    attendance_sessions ||--o{ connection_intervals : "attendance_session_id"
    attendance_sessions ||--o{ correction_requests : "attendance_session_id"
    organization_members ||--o{ correction_requests : "requester_member_id"
    organization_members |o--o{ correction_requests : "reviewed_by_member_id"
    organization_members ||--o{ student_standings : "member_id"
    teams |o--o{ student_standings : "team_id"
```

_References other modules (shown as empty boxes):_ `organization_members`, `scheduled_sessions`, `teams`.

## Audit

```mermaid
erDiagram
    audit_logs {
        uuid tenant_id PK
        uuid id PK
        varchar_256 action
        uuid actor_user_id FK
        jsonb after_json
        jsonb before_json
        varchar_40 category
        varchar_256 correlation_id
        varchar_64 ip_address
        bool is_platform_access
        timestamptz occurred_at
        varchar_1000 reason
        varchar_256 target_id
        varchar_256 target_type
    }
    users |o--o{ audit_logs : "actor_user_id"
```

_References other modules (shown as empty boxes):_ `users`.

## Billing

```mermaid
erDiagram
    invoices {
        uuid tenant_id PK,FK
        uuid id PK
        bigint amount_minor
        timestamptz created_at
        uuid created_by
        varchar_3 currency
        timestamptz issued_at
        varchar_256 number
        timestamptz paid_at
        varchar_1024 pdf_object_key
        date period_end
        date period_start
        varchar_256 provider_invoice_id
        varchar_40 status
        uuid subscription_id FK
        timestamptz updated_at
        uuid updated_by
    }
    payment_events {
        uuid id PK
        uuid organization_id FK
        jsonb payload_json
        timestamptz processed_at
        varchar_256 provider
        varchar_256 provider_event_id
        timestamptz received_at
        varchar_40 status
        varchar_256 type
    }
    payment_methods {
        uuid tenant_id PK
        uuid id PK
        varchar_256 brand
        timestamptz created_at
        uuid created_by
        int exp_month
        int exp_year
        bool is_default
        varchar_256 last4
        varchar_256 provider
        varchar_256 provider_payment_method_id
        timestamptz updated_at
        uuid updated_by
    }
    plan_features {
        uuid id PK
        timestamptz created_at
        uuid created_by
        bool enabled
        varchar_256 feature_key
        bigint limit_value
        uuid plan_id FK
        varchar_256 text_value
        timestamptz updated_at
        uuid updated_by
    }
    plans {
        uuid id PK
        varchar_256 code UK
        timestamptz created_at
        uuid created_by
        varchar_3 currency
        bool is_public
        varchar_256 name
        bigint price_per_seat_minor
        int trial_days
        timestamptz updated_at
        uuid updated_by
        int yearly_free_months
        xid xmin
    }
    subscriptions {
        uuid tenant_id PK,UK
        uuid id PK
        timestamptz canceled_at
        timestamptz created_at
        uuid created_by
        timestamptz current_period_end
        timestamptz current_period_start
        timestamptz grace_period_ends_at
        varchar_40 interval
        uuid plan_id FK
        varchar_256 provider_customer_id
        varchar_256 provider_subscription_id
        int seats
        varchar_40 status
        timestamptz trial_ends_at
        timestamptz trial_started_at
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    usage_meters {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        varchar_40 key
        numeric_18_3 limit_value
        date period_start
        timestamptz updated_at
        timestamptz updated_at_utc
        uuid updated_by
        numeric_18_3 used
    }
    subscriptions ||--o{ invoices : "subscription_id"
    organizations |o--o{ payment_events : "organization_id"
    plans ||--o{ plan_features : "plan_id"
    plans ||--o{ subscriptions : "plan_id"
```

_References other modules (shown as empty boxes):_ `organizations`.

## Identity

```mermaid
erDiagram
    devices {
        uuid id PK
        varchar_256 fingerprint_hash
        timestamptz first_seen_at
        varchar_256 label
        timestamptz last_seen_at
        uuid user_id FK
    }
    login_attempts {
        uuid id PK
        uuid device_id FK
        varchar_40 failure_reason
        varchar_64 ip_address
        timestamptz occurred_at
        varchar_20 phone_e164
        bool succeeded
    }
    otp_challenges {
        uuid id PK
        int attempt_count
        varchar_128 code_hash
        timestamptz created_at
        uuid device_id FK
        timestamptz expires_at
        varchar_64 ip_address
        int max_attempts
        varchar_20 phone_e164
        varchar_40 purpose
        varchar_40 status
        uuid user_id FK
        timestamptz verified_at
    }
    refresh_tokens {
        uuid id PK
        timestamptz created_at
        timestamptz expires_at
        uuid family_id
        uuid replaced_by_token_id
        timestamptz revoked_at
        uuid session_id FK
        varchar_128 token_hash UK
        timestamptz used_at
    }
    totp_credentials {
        uuid id PK
        timestamptz confirmed_at
        timestamptz created_at
        uuid created_by
        timestamptz last_used_at
        varchar_1024 secret_encrypted
        timestamptz updated_at
        uuid updated_by
        uuid user_id FK,UK
    }
    user_sessions {
        uuid id PK
        timestamptz created_at
        uuid device_id FK
        timestamptz expires_at
        varchar_64 ip_address
        timestamptz last_seen_at
        uuid organization_id FK
        timestamptz revoked_at
        uuid revoked_by_user_id
        varchar_1000 revoked_reason
        varchar_512 user_agent
        uuid user_id FK
    }
    users {
        uuid id PK
        timestamptz created_at
        uuid created_by
        varchar_256 full_name
        timestamptz locked_until
        timestamptz password_changed_at
        varchar_256 password_hash
        varchar_20 phone_e164 UK
        timestamptz phone_verified_at
        varchar_8 preferred_language
        varchar_256 privacy_version
        varchar_40 status
        timestamptz terms_accepted_at
        varchar_64 terms_accepted_ip
        varchar_256 terms_version
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    users |o--o{ devices : "user_id"
    devices |o--o{ login_attempts : "device_id"
    devices |o--o{ otp_challenges : "device_id"
    users |o--o{ otp_challenges : "user_id"
    user_sessions ||--o{ refresh_tokens : "session_id"
    users ||--o{ totp_credentials : "user_id"
    devices |o--o{ user_sessions : "device_id"
    organizations |o--o{ user_sessions : "organization_id"
    users ||--o{ user_sessions : "user_id"
```

_References other modules (shown as empty boxes):_ `organizations`.

## Messaging

```mermaid
erDiagram
    channel_members {
        uuid tenant_id PK,FK
        uuid id PK
        uuid channel_id FK
        timestamptz created_at
        uuid created_by
        timestamptz last_read_at
        uuid member_id FK
        timestamptz updated_at
        uuid updated_by
    }
    channels {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz archived_at
        timestamptz created_at
        uuid created_by
        varchar_40 kind
        varchar_256 name
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    messages {
        uuid tenant_id PK,FK
        uuid id PK
        varchar_8000 body
        uuid channel_id FK
        timestamptz deleted_at
        timestamptz edited_at
        uuid sender_member_id FK
        timestamptz sent_at
    }
    channels ||--o{ channel_members : "channel_id"
    organization_members ||--o{ channel_members : "member_id"
    teams |o--o{ channels : "team_id"
    channels ||--o{ messages : "channel_id"
    organization_members ||--o{ messages : "sender_member_id"
```

_References other modules (shown as empty boxes):_ `organization_members`, `teams`.

## Notifications

```mermaid
erDiagram
    notification_deliveries {
        uuid tenant_id PK,FK
        uuid id PK
        int attempt_count
        varchar_40 channel
        varchar_3 cost_currency
        bigint cost_minor
        timestamptz created_at
        uuid created_by
        varchar_256 destination
        varchar_256 error_code
        uuid notification_id FK
        varchar_256 provider
        varchar_256 provider_message_id
        timestamptz sent_at
        varchar_40 status
        varchar_256 template_key
        timestamptz updated_at
        uuid updated_by
    }
    notification_preferences {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        bool email
        bool in_app
        bool sms
        varchar_40 type
        timestamptz updated_at
        uuid updated_by
        uuid user_id FK
    }
    notifications {
        uuid tenant_id PK
        uuid id PK
        varchar_8000 body
        timestamptz created_at
        uuid created_by
        jsonb data_json
        timestamptz read_at
        uuid recipient_user_id FK
        varchar_256 title
        varchar_40 type
        timestamptz updated_at
        uuid updated_by
    }
    notifications |o--o{ notification_deliveries : "notification_id"
    users ||--o{ notification_preferences : "user_id"
    users ||--o{ notifications : "recipient_user_id"
```

_References other modules (shown as empty boxes):_ `users`.

## Pings

```mermaid
erDiagram
    ping_records {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        varchar_4000 message
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
```

## Platform

```mermaid
erDiagram
    company_registration_requests {
        uuid id PK
        varchar_256 applicant_name
        uuid applicant_user_id FK
        varchar_256 company_name
        timestamptz created_at
        uuid created_by
        uuid organization_id FK
        varchar_256 password_hash
        varchar_20 phone_e164
        varchar_1000 rejection_reason
        timestamptz reviewed_at
        uuid reviewed_by
        varchar_40 status
        varchar_256 student_count_band
        timestamptz terms_accepted_at
        varchar_256 terms_version
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    contact_leads {
        uuid id PK
        timestamptz created_at
        uuid created_by
        varchar_256 email
        varchar_4000 message
        varchar_256 name
        varchar_256 organization
        varchar_20 phone_e164
        varchar_40 status
        varchar_256 team_size_band
        timestamptz updated_at
        uuid updated_by
    }
    help_articles {
        uuid id PK
        varchar_8000 body
        varchar_256 category
        timestamptz created_at
        uuid created_by
        varchar_8 language
        int read_count
        varchar_100 slug
        varchar_40 status
        varchar_256 title
        timestamptz updated_at
        uuid updated_by
    }
    permissions {
        uuid id PK
        varchar_256 code UK
        timestamptz created_at
        uuid created_by
        varchar_1000 description
        timestamptz updated_at
        uuid updated_by
    }
    platform_settings {
        uuid id PK
        timestamptz created_at
        uuid created_by
        varchar_256 key UK
        timestamptz updated_at
        uuid updated_by
        varchar_2000 value
    }
    role_permissions {
        uuid role_id PK,FK
        uuid permission_id PK,FK
    }
    roles {
        uuid id PK
        varchar_256 code UK
        timestamptz created_at
        uuid created_by
        bool is_platform_scope
        varchar_256 name
        timestamptz updated_at
        uuid updated_by
    }
    sales_leads {
        uuid id PK
        varchar_256 contact_name
        timestamptz created_at
        uuid created_by
        varchar_256 email
        varchar_2000 notes
        uuid organization_id FK
        varchar_20 phone_e164
        varchar_40 status
        timestamptz updated_at
        uuid updated_by
    }
    support_access_grants {
        uuid id PK
        timestamptz created_at
        uuid created_by
        timestamptz expires_at
        uuid organization_id FK
        varchar_1000 reason
        timestamptz revoked_at
        uuid staff_user_id FK
        timestamptz starts_at
        timestamptz updated_at
        uuid updated_by
    }
    users |o--o{ company_registration_requests : "applicant_user_id"
    organizations |o--o{ company_registration_requests : "organization_id"
    permissions ||--o{ role_permissions : "permission_id"
    roles ||--o{ role_permissions : "role_id"
    organizations |o--o{ sales_leads : "organization_id"
    organizations ||--o{ support_access_grants : "organization_id"
    users ||--o{ support_access_grants : "staff_user_id"
```

_References other modules (shown as empty boxes):_ `organizations`, `users`.

## Recordings

```mermaid
erDiagram
    drive_connections {
        uuid tenant_id PK,FK,UK
        uuid id PK
        varchar_256 account_email
        timestamptz connected_at
        uuid connected_by_member_id FK
        timestamptz created_at
        uuid created_by
        varchar_256 error_code
        varchar_256 folder_id
        varchar_1024 folder_path
        timestamptz last_checked_at
        varchar_2048 refresh_token_encrypted
        varchar_1024 scopes
        varchar_40 status
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    recording_access_logs {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz accessed_at
        varchar_40 action
        varchar_64 ip_address
        uuid member_id FK
        uuid recording_id FK
    }
    recording_consents {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz consented_at
        uuid guest_identity_id FK
        varchar_64 ip_address
        uuid member_id FK
        varchar_256 notice_version
        uuid recording_id FK
    }
    recordings {
        uuid tenant_id PK,FK
        uuid id PK
        int attempt_count
        timestamptz created_at
        uuid created_by
        timestamptz deleted_at
        varchar_256 drive_file_id
        varchar_2048 drive_web_link
        int duration_seconds
        varchar_256 egress_id
        timestamptz ended_at
        varchar_256 failure_code
        varchar_1000 failure_message
        varchar_256 file_name
        int max_attempts
        timestamptz next_retry_at
        uuid room_id FK
        uuid scheduled_session_id FK
        bigint size_bytes
        timestamptz started_at
        uuid started_by_member_id FK
        varchar_40 status
        uuid team_id FK
        varchar_1024 temp_object_key
        timestamptz updated_at
        uuid updated_by
        int upload_progress_percent
        varchar_2048 upload_session_uri
        timestamptz uploaded_at
        xid xmin
    }
    upload_attempts {
        uuid tenant_id PK,FK
        uuid id PK
        int attempt_number
        varchar_256 error_code
        timestamptz finished_at
        int http_status
        varchar_40 outcome
        uuid recording_id FK
        timestamptz started_at
    }
    organization_members |o--o{ drive_connections : "connected_by_member_id"
    organization_members ||--o{ recording_access_logs : "member_id"
    recordings ||--o{ recording_access_logs : "recording_id"
    guest_identities |o--o{ recording_consents : "guest_identity_id"
    organization_members |o--o{ recording_consents : "member_id"
    recordings ||--o{ recording_consents : "recording_id"
    rooms |o--o{ recordings : "room_id"
    scheduled_sessions |o--o{ recordings : "scheduled_session_id"
    organization_members ||--o{ recordings : "started_by_member_id"
    teams |o--o{ recordings : "team_id"
    recordings ||--o{ upload_attempts : "recording_id"
```

_References other modules (shown as empty boxes):_ `guest_identities`, `organization_members`, `rooms`, `scheduled_sessions`, `teams`.

## Reporting

```mermaid
erDiagram
    daily_attendance_summaries {
        uuid tenant_id PK,FK
        uuid id PK
        int absent
        bigint connected_seconds
        timestamptz created_at
        uuid created_by
        date date
        int excused
        int expected
        int late
        int on_time
        int pending_review
        int present
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
    }
    export_jobs {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz completed_at
        timestamptz created_at
        uuid created_by
        varchar_256 error_code
        timestamptz expires_at
        varchar_40 kind
        varchar_1024 object_key
        jsonb parameters_json
        uuid requested_by_member_id FK
        int row_count
        varchar_40 status
        timestamptz updated_at
        uuid updated_by
    }
    member_period_summaries {
        uuid tenant_id PK,FK
        uuid id PK
        numeric_18_3 average_lateness_minutes
        bigint connected_seconds
        timestamptz created_at
        uuid created_by
        int left_early_count
        uuid member_id FK
        varchar_40 period
        date period_start
        numeric_18_3 punctuality_percent
        bigint scheduled_seconds
        int sessions_attended
        int sessions_scheduled
        timestamptz updated_at
        uuid updated_by
    }
    report_schedules {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        int day_of_week
        bool enabled
        varchar_40 frequency
        timestamptz last_run_at
        jsonb recipients_json
        time_without_time_zone send_at_local_time
        timestamptz updated_at
        uuid updated_by
    }
    teams |o--o{ daily_attendance_summaries : "team_id"
    organization_members ||--o{ export_jobs : "requested_by_member_id"
    organization_members ||--o{ member_period_summaries : "member_id"
```

_References other modules (shown as empty boxes):_ `organization_members`, `teams`.

## Scheduling

```mermaid
erDiagram
    absences {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        uuid decided_by_member_id FK
        date from_date
        uuid member_id FK
        varchar_1000 reason
        varchar_40 status
        date to_date
        timestamptz updated_at
        uuid updated_by
    }
    holidays {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        date date
        varchar_256 name
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
    }
    schedule_rule_members {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        uuid member_id FK
        uuid rule_id FK
        timestamptz updated_at
        uuid updated_by
    }
    schedule_rule_versions {
        uuid tenant_id PK,FK
        uuid id PK
        bool counts_toward_attendance
        timestamptz created_at
        uuid created_by
        int days
        date effective_from
        time_without_time_zone end_local_time
        int grace_minutes
        uuid rule_id FK
        time_without_time_zone start_local_time
        varchar_64 time_zone_id
        timestamptz updated_at
        uuid updated_by
        int version_number
    }
    schedule_rules {
        uuid tenant_id PK,FK
        uuid id PK
        varchar_40 audience
        timestamptz created_at
        uuid created_by
        uuid current_version_id FK
        timestamptz ended_at
        varchar_40 kind
        varchar_256 name
        uuid room_id FK
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
        uuid workspace_id FK
        xid xmin
    }
    scheduled_sessions {
        uuid tenant_id PK,FK
        uuid id PK
        varchar_1000 cancelled_reason
        bool counts_toward_attendance
        timestamptz created_at
        uuid created_by
        timestamptz ends_at_utc
        timestamptz finalized_at
        int grace_minutes
        varchar_40 kind
        jsonb policy_snapshot_json
        uuid room_id FK
        uuid rule_id FK
        uuid rule_version_id FK
        timestamptz starts_at_utc
        varchar_40 status
        uuid team_id FK
        varchar_64 time_zone_id
        varchar_256 title
        timestamptz updated_at
        uuid updated_by
        timestamptz verification_window_ends_at_utc
        uuid workspace_id FK
        xid xmin
    }
    session_notes {
        uuid tenant_id PK,FK
        uuid id PK
        uuid author_member_id FK
        varchar_8000 body
        timestamptz created_at
        uuid created_by
        uuid session_id FK
        timestamptz updated_at
        uuid updated_by
    }
    organization_members |o--o{ absences : "decided_by_member_id"
    organization_members ||--o{ absences : "member_id"
    teams |o--o{ holidays : "team_id"
    organization_members ||--o{ schedule_rule_members : "member_id"
    schedule_rules ||--o{ schedule_rule_members : "rule_id"
    schedule_rules ||--o{ schedule_rule_versions : "rule_id"
    schedule_rule_versions |o--o{ schedule_rules : "current_version_id"
    rooms |o--o{ schedule_rules : "room_id"
    teams |o--o{ schedule_rules : "team_id"
    workspaces |o--o{ schedule_rules : "workspace_id"
    rooms |o--o{ scheduled_sessions : "room_id"
    schedule_rules |o--o{ scheduled_sessions : "rule_id"
    schedule_rule_versions |o--o{ scheduled_sessions : "rule_version_id"
    teams |o--o{ scheduled_sessions : "team_id"
    workspaces |o--o{ scheduled_sessions : "workspace_id"
    organization_members ||--o{ session_notes : "author_member_id"
    scheduled_sessions ||--o{ session_notes : "session_id"
```

_References other modules (shown as empty boxes):_ `organization_members`, `rooms`, `teams`, `workspaces`.

## Tenancy

```mermaid
erDiagram
    attendance_policies {
        uuid tenant_id PK
        uuid id PK
        bool allow_breaks
        timestamptz created_at
        uuid created_by
        int disconnect_grace_seconds
        int early_join_window_minutes
        timestamptz effective_from
        int grace_minutes
        int heartbeat_seconds
        bool lateness_alerts_for_mentors
        int min_attendance_percent
        varchar_64 time_zone_id
        bool track_idle
        timestamptz updated_at
        uuid updated_by
        int verification_window_minutes
        int version
    }
    invitation_batches {
        uuid tenant_id PK,FK
        uuid id PK
        int accepted_count
        timestamptz created_at
        uuid created_by
        uuid created_by_member_id FK
        uuid role_id FK
        uuid team_id FK
        int total_count
        timestamptz updated_at
        uuid updated_by
    }
    invitations {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz accepted_at
        uuid accepted_by_user_id FK
        uuid batch_id FK
        timestamptz created_at
        uuid created_by
        timestamptz expires_at
        uuid invited_by_member_id FK
        timestamptz last_sent_at
        varchar_20 phone_e164
        int resend_count
        timestamptz revoked_at
        uuid role_id FK
        varchar_40 status
        uuid team_id FK
        varchar_128 token_hash UK
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    mentor_assignments {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz assigned_at
        timestamptz created_at
        uuid created_by
        uuid mentor_member_id FK
        uuid team_id FK
        timestamptz unassigned_at
        timestamptz updated_at
        uuid updated_by
    }
    organization_members {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        uuid invited_by_member_id FK
        timestamptz joined_at
        timestamptz last_seen_at
        timestamptz removed_at
        uuid role_id FK
        varchar_40 status
        timestamptz suspended_at
        timestamptz updated_at
        uuid updated_by
        uuid user_id FK,UK
        xid xmin
    }
    organization_policies {
        uuid tenant_id PK,UK
        uuid id PK
        timestamptz created_at
        uuid created_by
        bool daily_summary_email_enabled
        uuid default_guest_role_id FK
        varchar_40 guest_approval
        bool mentors_may_record
        varchar_4000 recording_consent_notice
        int recording_retention_days
        bool recordings_allowed
        int session_timeout_minutes
        timestamptz updated_at
        uuid updated_by
    }
    organizations {
        uuid id PK
        timestamptz approved_at
        uuid approved_by
        varchar_2 country_code
        timestamptz created_at
        uuid created_by
        varchar_8 language
        varchar_256 name
        jsonb settings_json
        varchar_100 slug UK
        varchar_40 status
        varchar_256 student_count_band
        timestamptz suspended_at
        varchar_1000 suspension_reason
        varchar_64 time_zone_id
        timestamptz trial_ends_at
        timestamptz updated_at
        uuid updated_by
        int week_starts_on
        xid xmin
    }
    team_members {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        timestamptz joined_at
        timestamptz left_at
        uuid member_id FK
        uuid team_id FK
        timestamptz updated_at
        uuid updated_by
    }
    teams {
        uuid tenant_id PK
        uuid id PK
        timestamptz archived_at
        timestamptz created_at
        uuid created_by
        varchar_1000 description
        varchar_256 name
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    tenant_feature_flags {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        bool enabled
        varchar_256 key
        timestamptz updated_at
        uuid updated_by
    }
    roles ||--o{ invitation_batches : "role_id"
    organization_members ||--o{ invitation_batches : "created_by_member_id"
    teams |o--o{ invitation_batches : "team_id"
    users |o--o{ invitations : "accepted_by_user_id"
    roles ||--o{ invitations : "role_id"
    invitation_batches |o--o{ invitations : "batch_id"
    organization_members ||--o{ invitations : "invited_by_member_id"
    teams |o--o{ invitations : "team_id"
    organization_members ||--o{ mentor_assignments : "mentor_member_id"
    teams ||--o{ mentor_assignments : "team_id"
    roles ||--o{ organization_members : "role_id"
    users ||--o{ organization_members : "user_id"
    organization_members |o--o{ organization_members : "invited_by_member_id"
    roles |o--o{ organization_policies : "default_guest_role_id"
    organization_members ||--o{ team_members : "member_id"
    teams ||--o{ team_members : "team_id"
```

_References other modules (shown as empty boxes):_ `roles`, `users`.

## Workspaces

```mermaid
erDiagram
    access_link_usages {
        uuid tenant_id PK,FK
        uuid id PK
        uuid guest_identity_id FK
        varchar_64 ip_address
        uuid link_id FK
        varchar_40 outcome
        timestamptz used_at
        varchar_512 user_agent
        uuid user_id FK
    }
    access_links {
        uuid tenant_id PK,FK
        uuid id PK
        bool allow_camera
        bool allow_chat
        bool allow_microphone
        bool allow_screen_share
        varchar_20 bound_phone_e164
        uuid bound_user_id FK
        timestamptz created_at
        uuid created_by
        uuid created_by_member_id FK
        timestamptz expires_at
        bool host_approval_required
        int max_uses
        timestamptz revoked_at
        uuid revoked_by_member_id FK
        uuid room_id FK
        varchar_128 token_hash UK
        varchar_40 type
        timestamptz updated_at
        uuid updated_by
        int use_count
        timestamptz used_at
        uuid workspace_id FK
        xid xmin
    }
    guest_identities {
        uuid tenant_id PK,FK
        uuid id PK
        uuid access_link_id FK
        timestamptz created_at
        uuid created_by
        varchar_256 display_name
        timestamptz expires_at
        timestamptz updated_at
        uuid updated_by
    }
    guest_join_requests {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        timestamptz decided_at
        uuid decided_by_member_id FK
        uuid guest_identity_id FK
        uuid link_id FK
        timestamptz requested_at
        uuid room_id FK
        varchar_40 status
        timestamptz updated_at
        uuid updated_by
    }
    guest_minute_usages {
        uuid tenant_id PK
        uuid id PK
        timestamptz created_at
        uuid created_by
        bigint minutes
        date period_month
        timestamptz updated_at
        uuid updated_by
    }
    map_versions {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz created_at
        uuid created_by
        jsonb data_json
        int grid_height
        int grid_width
        timestamptz published_at
        uuid published_by_member_id FK
        int schema_version
        timestamptz updated_at
        uuid updated_by
        int version_number
        uuid workspace_id FK
    }
    room_access_rules {
        uuid tenant_id PK,FK
        uuid id PK
        bool allow_camera
        bool allow_microphone
        bool allow_screen_share
        timestamptz created_at
        uuid created_by
        bool guests_allowed
        bool recording_allowed
        uuid room_id FK
        timestamptz updated_at
        uuid updated_by
        varchar_40 visibility
    }
    rooms {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz archived_at
        jsonb boundary_json
        int capacity
        timestamptz created_at
        uuid created_by
        varchar_256 name
        int sort_order
        varchar_40 type
        timestamptz updated_at
        uuid updated_by
        uuid workspace_id FK
        xid xmin
    }
    workspaces {
        uuid tenant_id PK,FK
        uuid id PK
        timestamptz archived_at
        timestamptz created_at
        uuid created_by
        uuid current_map_version_id FK
        bool is_default
        varchar_256 name
        varchar_100 slug
        timestamptz updated_at
        uuid updated_by
        xid xmin
    }
    users |o--o{ access_link_usages : "user_id"
    guest_identities |o--o{ access_link_usages : "guest_identity_id"
    access_links ||--o{ access_link_usages : "link_id"
    users |o--o{ access_links : "bound_user_id"
    organization_members ||--o{ access_links : "created_by_member_id"
    organization_members |o--o{ access_links : "revoked_by_member_id"
    rooms |o--o{ access_links : "room_id"
    workspaces |o--o{ access_links : "workspace_id"
    access_links ||--o{ guest_identities : "access_link_id"
    organization_members |o--o{ guest_join_requests : "decided_by_member_id"
    guest_identities ||--o{ guest_join_requests : "guest_identity_id"
    access_links ||--o{ guest_join_requests : "link_id"
    rooms |o--o{ guest_join_requests : "room_id"
    organization_members |o--o{ map_versions : "published_by_member_id"
    workspaces ||--o{ map_versions : "workspace_id"
    rooms ||--o{ room_access_rules : "room_id"
    workspaces ||--o{ rooms : "workspace_id"
    map_versions |o--o{ workspaces : "current_map_version_id"
```

_References other modules (shown as empty boxes):_ `organization_members`, `users`.
