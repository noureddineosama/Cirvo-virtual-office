# ADR-011: Seat counting and plan enforcement

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Plans are priced per seat; the design shows Academy as 'unlimited members' but also a 60-seat cap, and usage meters for seats, spaces, recording GB and guest minutes.

## Decision
Recommendation: a seat is an **Active member including mentors**; pending invitations and guests do not consume seats; guests are metered in guest minutes. Entitlements are enforced in handlers via `IEntitlementService`. At 100% of a meter: warn at 80%, block new invitations/rooms at 100% for hard limits, never delete data; downgrades make over-limit data read-only/archived.

## Consequences
Predictable billing and no data loss. Product must resolve the Academy cap wording and fill the 'not listed' plan cells before Phase 11.
