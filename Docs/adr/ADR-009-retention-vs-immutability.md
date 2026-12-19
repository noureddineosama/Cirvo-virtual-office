# ADR-009: Retention vs immutable history

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
The design offers a 'delete attendance data older than one year' action, while attendance history and audit logs must be append-only and reports reproducible.

## Decision
Deletion is never an ad-hoc button: a `RetentionPolicyJob` executes the configured retention (raw attendance events 13 months online then aggregated; recordings per org setting, default 90 days; audit log >= 2 years, never deleted by tenants) and writes an audit record. Aggregates, adjustments and correction requests live as long as the organization. A destructive manual purge, if kept, needs a second-admin confirmation. Full matrix: roadmap section 12.

## Consequences
Reports stay reproducible and the audit trail intact. Requires legal confirmation of periods (Docs/compliance-and-hosting.md).
