# ADR-007: Account model

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
Login is phone + password. The design shows one organization per account; students never self-register; admins create accounts via SMS invitations. SRS section 16 leaves phone uniqueness open.

## Decision
Recommendation: phone number (E.164) is **globally unique**; a user belongs to **one active organization** at a time (multi-organization membership is a later feature flag); accounts are created by invitation in `Invited` state and activated by accepting the SMS and setting a password (no admin ever sees a password); an admin phone change requires a reason, revokes sessions and notifies the old number.

## Consequences
Simplest security story (no cross-org enumeration, one identity). A person working with two organizations needs two phone numbers until multi-org ships. Must be confirmed before Phase 2.
