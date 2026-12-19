# Compliance and Hosting Decision Record

> **Status: questions and defaults only.** This document does not state what the law requires. Applicability of Egypt's personal-data protection law (Law 151 of 2020) or any other regime, data-residency obligations and recording-consent wording **must be confirmed by qualified counsel**. Engineering has designed so that each item below can be satisfied by configuration or small changes, not rework.

## Launch assumptions (from the design)
- Market: Egypt (+20, `Africa/Cairo`, billing currency USD). Wireframes showing Kuwait are ignored (open decision D-06).
- Users: phone-number-only students; admins/mentors may have email. Arabic and English, RTL support.
- Data: names, phone numbers, attendance and connection logs, session recordings (video/audio of people), organization billing data.

## Questions for counsel (owner: product owner)
| # | Question | Engineering impact | Status |
|---|---|---|---|
| L-01 | Does the Egyptian personal-data protection law apply to us as processor/controller, and what registration or licensing is required? | Region choice, DPA templates, records of processing | Open |
| L-02 | Is in-country or MENA-region hosting required for personal data and recordings? | Cloud region, backup location, Google Drive (customer-owned) implications | Open |
| L-03 | Recording-consent wording and whether consent must be per session or one-time | `RecordingConsent` records and consent dialog copy | Open |
| L-04 | Processing of minors' data, if any students are under 18 | Guardian consent, extra retention limits | Open |
| L-05 | Retention periods and deletion obligations (audit log, attendance, recordings) | `RetentionPolicyJob` defaults (ADR-009, roadmap section 12) | Open |
| L-06 | SMS sender registration and anti-spam rules for Egyptian operators | Provider choice, sender ID approval lead time | Open |
| L-07 | Cross-border transfers (SMS provider, Sentry, email, Google APIs) | Subprocessor list, DPAs, PII scrubbing in telemetry | Open |
| L-08 | Terms of Service and Privacy Policy versions; what acceptance must be stored | `terms_version`, `privacy_version`, timestamp, IP on registration and invite acceptance (Phase 2) | Open |

## Engineering defaults already built into the plan
- Tenant isolation in five layers; per-tenant export and erase tooling (Phase 13).
- Retention enforced by an audited job, never ad hoc; raw events 13 months online, audit log at least 2 years.
- Encryption in transit (TLS 1.2+) and at rest; Drive tokens encrypted; secrets only in a secret manager.
- PII minimization in logs and exports; admin phone-number visibility gated by permission and exports logged.
- Customer-owned storage for recordings (the organization's Google Drive); temp copies deleted after upload.
- Terms/Privacy versions recorded at acceptance with a re-acceptance flow when versions change.

## Hosting decision (ADR-014, Proposed)
Decide in this order once L-01/L-02 are answered:
1. **Region** satisfying residency (if any), with low latency to Egypt/MENA for real-time features.
2. **Platform** (managed Kubernetes or container service) with managed PostgreSQL (HA + PITR), managed Redis, object storage, CDN/WAF.
3. **Subprocessors** list (SMS, email, error tracking, LiveKit hosting, Google).
4. **Backups and DR:** RPO <= 5 min, RTO <= 1 h (roadmap section 13.1), restore drill before the pilot.

| Item | Decision | Date | By |
|---|---|---|---|
| Cloud and region | TBD | | |
| LiveKit: self-hosted vs LiveKit Cloud | TBD | | |
| SMS provider | TBD (D-03) | | |
| Counsel review of consent + retention wording | TBD | | |

## Early lead-time tasks
- **Google OAuth consent-screen verification** can take weeks: start it as soon as the scopes (`drive.file`) are final.
- **SMS sender ID registration** with Egyptian operators.
