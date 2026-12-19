# ADR-005: Recording topology

- **Status:** Accepted
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Recordings must end up in each organization's Google Drive without duplicates, surviving Drive outages and revoked grants (SRS section 8).

## Decision
LiveKit Egress writes to temporary S3-compatible storage; a Hangfire job (`recordings` queue) performs a resumable Drive upload with a persisted upload-session URI, exponential backoff and jitter, max 5 attempts, and an idempotency key (recording id, checked via Drive appProperties). Own state machine: Queued -> Uploading -> Uploaded | Retrying -> Failed. Temp files are deleted on success (max 7 days on failure). Drive OAuth uses PKCE and the minimal `drive.file` scope with encrypted refresh tokens.

## Consequences
Decouples recording from Drive availability. Needs object storage and an Egress deployment. The Drive-at-scale spike is tracked in Docs/spikes.md.
