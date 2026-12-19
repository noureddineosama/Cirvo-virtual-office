# Architecture Decision Records

One file per decision, numbered, never rewritten after acceptance - supersede with a new ADR instead.
Status values: **Proposed** (recommendation awaiting the product owner), **Accepted**, **Superseded by ADR-nnn**.

| ADR | Title | Status |
|---|---|---|
| [001](ADR-001-architecture-style.md) | Architecture style: classic 4-layer Clean Architecture, single deployable API | Accepted |
| [002](ADR-002-multi-tenancy.md) | Multi-tenancy: pool model with `tenant_id` + forced RLS | Accepted |
| [003](ADR-003-cqrs-library.md) | CQRS: in-house source-free dispatcher + pipeline behaviors | Accepted |
| [004](ADR-004-world-server.md) | Real-time: separate .NET World Server (SignalR) | Accepted |
| [005](ADR-005-recording-topology.md) | Recording topology: LiveKit Egress -> object storage -> Drive | Accepted |
| [006](ADR-006-wolverine-outbox.md) | Outbox/inbox: Wolverine, with custom fallback | Accepted (spike-gated) |
| [007](ADR-007-account-model.md) | Account model: global phone uniqueness, one active organization per user | Proposed |
| [008](ADR-008-registration-approval.md) | Company registration requires platform approval | Proposed |
| [009](ADR-009-retention-vs-immutability.md) | Retention vs immutable history | Proposed |
| [010](ADR-010-verified-join.md) | Definition of "verified join" and session lifecycle | Proposed |
| [011](ADR-011-seat-counting.md) | Seat counting and plan enforcement | Proposed |
| [012](ADR-012-local-orchestration.md) | Local orchestration: docker-compose now, Aspire deferred | Accepted |
| [013](ADR-013-load-test-runner.md) | Load-test runner: NBomber vs k6 | Proposed |
| [014](ADR-014-hosting-and-delivery.md) | Hosting, environments and delivery | Proposed |

Template: Context / Decision / Consequences (see any ADR).
