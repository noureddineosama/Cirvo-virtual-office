# ADR-006: Outbox/inbox with Wolverine

- **Status:** Accepted (gated by the Phase 1 spike)
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Integration events must be published atomically with the aggregate change and consumed idempotently. MassTransit v9 is commercial; a hand-rolled outbox is costly to maintain.

## Decision
Wolverine (MIT) owns integration events only: transactional outbox + inbox on PostgreSQL (schema `messaging`), durable local queues, retries, dead-letter queue. Application depends on `IIntegrationEventPublisher`; Wolverine never appears in Domain or controllers (architecture test). Commands/queries stay on ADR-003. Hangfire stays for scheduled/long jobs. A time-boxed spike (<= 2 days) confirms .NET 11 + EF Core 11 + Npgsql + PgBouncer compatibility; if it fails we implement the custom outbox_messages/inbox_messages tables behind the same abstraction.

## Consequences
Rich durability for free; the abstraction makes the fallback invisible. Risk: Wolverine 7.x on .NET 11 - validated by the spike before more code depends on it.
