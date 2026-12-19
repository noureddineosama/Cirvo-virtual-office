# Open Decisions Log

Single source of truth for decisions that block backend work (roadmap section 15, SRS section 16, Figma audit section 10).
**Owner** = who must decide. **Recommendation** = engineering's proposal; nothing here is decided until the status says **Decided**.
**Needed by** = the phase that cannot start (or cannot finish) without it. Update the status and link the ADR when closed.

| # | Decision | Recommendation | Owner | Needed by | Status | ADR |
|---|---|---|---|---|---|---|
| D-01 | Product name | **Cirvo** (namespaces `Cirvo.*`, cirvo.app) | Product owner | P0 | **Decided** | - |
| D-02 | Phone uniqueness / org membership | Globally unique phone; one active organization per user | Product owner | P2 | Open | ADR-007 |
| D-03 | SMS/OTP provider for Egypt (+20) and cost model | Shortlist 2 providers with local sender-ID support; abstraction `ISmsSender` makes it swappable | Product owner + backend lead | P2 | Open | - |
| D-04 | Password policy | Minimum 12 characters, configurable `PasswordPolicy`, same rule for register/reset/admin-created | Product owner + design | P2 | Open | - |
| D-05 | OTP length, TTL, resend cooldown | 6 digits, 5 min, 30-60 s cooldown, max 5 attempts | Product owner + design | P2 | Open | - |
| D-06 | Launch market (Egypt vs Kuwait wireframes) | Egypt: +20, Africa/Cairo, USD | Product owner | P2 | Open | - |
| D-07 | Registration review: who reviews, what is verified, SLA, applicant notification channel | Platform super admin; SMS + email; 1 business day SLA | Product owner | P3b | Open | ADR-008 |
| D-08 | Mentor sessions vs shift attendance semantics | Sessions | Product owner | P5 | Open | - |
| D-09 | Do optional sessions (office hours) count toward attendance %? | No (reported separately) | Product owner | P5 | Open | - |
| D-10 | Definition of "first verified join"; early-join window | Heartbeat-confirmed presence in the workspace after `start - early window` | Product owner | P6 | Open | ADR-010 |
| D-11 | Verification-window length and reconnect grace | Verification 30 min after session end; reconnect grace ~3 missed heartbeats (90 s) | Product owner | P6 | Open | ADR-010 |
| D-12 | Who approves correction requests | Any org admin; cohort mentor recommends only | Product owner | P6 | Open | - |
| D-13 | "Delete attendance data older than one year": hard delete vs archive | Retention-policy job only (archive/aggregate) + second-admin confirmation | Product owner + counsel | P6/P13 | Open | ADR-009 |
| D-14 | Retention defaults per plan (matrix, roadmap section 12) | Adopt proposed matrix | Product owner + counsel | P10/P11 | Open | ADR-009 |
| D-15 | Concurrency target for the first release | Set from the capacity campaign; interim 500 concurrent users per world shard to size infrastructure | Backend lead | P8 | Open | ADR-004 |
| D-16 | 2D world model (isometric camera over a 2D logical grid) | Server authority on a 2D grid; camera is client-only | Backend lead + design | P8 | Open | ADR-004 |
| D-17 | Recording trigger and consent rules | Host starts; org policy AND room flag AND host permission; per-participant consent stored | Product owner + counsel | P10 | Open | ADR-005 |
| D-18 | Drive ownership | Per organization (SRS recommendation) | Product owner | P10 | Open | ADR-005 |
| D-19 | Drive folder depth (Year/Month vs Team/Session) | Org/Year/Month (team names are sensitive in paths) | Product owner | P10 | Open | - |
| D-20 | Seat definition, caps and behavior at 100% of a meter | Active members incl. mentors; warn at 80%, block new at 100%, never delete | Product owner | P11 | Open | ADR-011 |
| D-21 | Fill "Not listed" plan cells (CSV export on paid plans, guest links on Starter) | CSV export on every plan; guest links on Academy+ | Product owner | P11 | Open | ADR-011 |
| D-22 | Payment provider and currency | Stripe, USD; manual invoicing for the pilot | Product owner | P11 | Open | - |
| D-23 | Messaging in MVP or behind a flag | Behind a feature flag | Product owner | P12b | Open | - |
| D-24 | Help-center content: CMS or in-app table | `HelpArticle` table first | Product owner | P12b | Open | - |
| D-25 | Dark mode / Arabic: per-user or per-org | Per-user preference with org default | Product owner + design | P12b | Open | - |
| D-26 | Do students have email addresses; who gets email summaries/invoices | Phone-only students; email for admins/mentors | Product owner | P12b | Open | - |
| D-27 | Guest approval precedence | Org policy is the floor; a link may only be stricter | Product owner | P4 | Open | - |
| D-28 | Hosting cloud/region and data-protection law applicability | See `compliance-and-hosting.md` | Product owner + counsel | P0/P14 | Open | ADR-014 |
| D-29 | Load-test runner licence (NBomber vs k6) | Verify licence; k6 fallback | Backend lead | P8 (first scenarios earlier) | Open | ADR-013 |
| D-30 | Marketing claims on the public site (orgs, users, hours, uptime) | Remove or source from real metrics before launch | Product owner | P12b | Open | - |

## How to close a decision
1. Change **Status** to **Decided**, add the date and the final answer in the Recommendation column.
2. If it changes the architecture, add or update the ADR (status **Accepted**).
3. Link the decision in the PR that implements it.

## Blocking summary
- **Before Phase 2 can start:** D-02, D-03, D-04, D-05, D-06.
- **Before Phase 3b:** D-07 and the design hand-off gate (`design-handoff.md`).
