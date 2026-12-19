# ADR-012: Local orchestration

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
The roadmap asked for an Aspire AppHost that starts the dev stack with one command.

## Decision
Use docker-compose (`deploy/docker-compose.yml` + `deploy/dev-up.ps1`) as the supported one-command dev stack: Postgres, PgBouncer (transaction mode), Redis, Seq, Mailpit, MinIO, LiveKit. A .NET Aspire AppHost is **deferred** until Aspire packages are confirmed for .NET 11 and the Worker and World Server hosts exist (Phases 1 and 8), when it adds real value (service discovery, launching the .NET hosts).

## Consequences
Works today with only Docker. Developers run the API from the IDE against the compose stack. Revisit when the second .NET host lands.
