# ADR-004: World Server

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
SRS section 11 requires avatar movement not to go through the core API; the SRS proposes Node.js.

## Decision
A separate ASP.NET Core host using SignalR + MessagePack, Redis backplane/state, authoritative server-side movement on a 2D logical grid (camera rotation/zoom is client-only), sharded by workspace. It emits attendance signals through a Redis Stream and reads room rules via integration events. Details: roadmap section 10.

## Consequences
One language and shared contracts; scales independently of the API. Requires sticky routing and a shard registry. Capacity numbers come from the NBomber/k6 campaign, not assumptions.
