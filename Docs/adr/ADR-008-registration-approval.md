# ADR-008: Company registration approval

- **Status:** Proposed
- **Date:** 2026-12-19
- **Deciders:** Product owner, backend lead

## Context
The design makes organization creation a request that a platform admin approves; sign-in shows pending/rejected notices. Not in the SRS.

## Decision
Registration creates a `CompanyRegistrationRequest` (Pending) and a dormant applicant user; a super admin approves (provisions organization, first admin, default policies, 14-day trial, default workspace) or rejects with a reason. Pending/rejected notices are returned only after phone + password are verified, so they never leak whether a phone or company exists. The endpoint is anonymous, rate-limited, CAPTCHA-protected and deduplicated by phone. Re-application = new request.

## Consequences
Needs agreed screens (design hand-off gate) and an owner/SLA for reviews. Everything is audited; state machine in roadmap section 6.3.
