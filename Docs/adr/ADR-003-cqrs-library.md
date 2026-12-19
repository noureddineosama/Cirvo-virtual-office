# ADR-003: CQRS dispatcher

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
MediatR is now commercially licensed. We still want commands/queries with cross-cutting behaviors.

## Decision
A small in-house dispatcher (`Sender`) with explicit pipeline behaviors: Logging, TenantResolution, Authorization, Validation, Idempotency, Transaction, Caching. Handlers are one per use case and return `Result<T>`. Source-generated `Mediator` (martinothamar) remains the drop-in alternative if the dispatcher grows complex.

## Consequences
No licence risk and full control of ordering. We own the maintenance. One dispatcher per concern: commands/queries use this; integration events use Wolverine (ADR-006).
