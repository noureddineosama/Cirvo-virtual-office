# ADR-010: Verified join and session lifecycle

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Lateness = first verified join - scheduled start, minus grace. 'Verified join' is undefined in the SRS; the design shows a 5:55 PM join counting as 0 lateness for a 6:00 session.

## Decision
Recommendation: a verified join is the first **heartbeat-confirmed presence in the workspace** after `session_start - early_join_window`. Joins before the window do not count; earlier joins inside it produce zero lateness. Server time is the source of truth. Session lifecycle: Scheduled -> Live -> Ended -> Finalized (after the verification window); statuses are provisional until finalization. Defaults to confirm: early window, verification window length, disconnect grace (about 3 missed heartbeats).

## Consequences
Deterministic, testable calculator. Studio-room cohorts count from workspace presence, not room entry. Must be fixed before Phase 6.
