# ADR-002: Multi-tenancy

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Tenant = Organization. SRS section 11 forbids cross-organization access and requires IDOR testing on every API family.

## Decision
Pool model: one database, one schema, `tenant_id` on every tenant table (part of keys), enforced in five layers: tenant claim + membership, EF global query filter, PostgreSQL **forced** row-level security with a low-privilege `cirvo_app` role (no owner, no BYPASSRLS), tenant-scoped cache/jobs/messages/real-time groups/files, and an automated isolation suite with a mutation guard. The tenant id is applied with `set_config('app.tenant_id', id, true)` at the start of every transaction (safe behind PgBouncer transaction pooling). Schema-per-tenant is rejected (migration cost grows with tenant count). Silo (dedicated DB) is reserved for an enterprise tier.

## Consequences
Cheapest to operate and migrate. A bug in application code cannot leak data because RLS is the backstop. Cost: every table needs policy plumbing and tests; reads outside a transaction see no rows (fail closed). Wolverine tables are not tenant-scoped and are excluded from RLS.
