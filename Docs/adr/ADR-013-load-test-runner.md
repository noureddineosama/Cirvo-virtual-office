# ADR-013: Load-test runner

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
The plan uses NBomber (HTTP + WebSocket scenarios). Its licence terms for organizational/commercial use were not verified.

## Decision
Do not reference NBomber until the licence is confirmed. Scenarios are written behind an `IScenarioFactory` seam so the runner can be NBomber or k6 (OSS). `tests/Cirvo.LoadTests` exists as an empty host; the nightly workflow runs it against staging only.

## Consequences
No licence surprise. If NBomber is unsuitable we write k6 scripts for the same scenarios.
