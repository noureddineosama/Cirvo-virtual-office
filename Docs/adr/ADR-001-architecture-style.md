# ADR-001: Architecture style

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
The SRS suggests Laravel + Node. The product owner chose .NET 11. The first plan was a modular monolith with one DbContext per module; the product owner then chose a simpler layout.

## Decision
A classic 4-layer Clean Architecture: `Cirvo.Domain`, `Cirvo.Application`, `Cirvo.Infrastructure`, `Cirvo.Api`, with one `AppDbContext`. Features are folders inside each layer (e.g. `Application/Features/Pings`). Dependencies point inward only. The real-time World Server and Hangfire worker are separate hosts added later. No microservices (SRS section 10: avoid premature microservices). This supersedes roadmap section 3.2/3.3 (modular layout).

## Consequences
Simple to navigate and test. Module boundaries are folder conventions, enforced by NetArchTest layering tests rather than separate assemblies, so discipline matters. A feature can still be extracted later because cross-feature communication goes through integration events (ADR-006).
