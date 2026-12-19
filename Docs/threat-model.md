# Threat Model (STRIDE) - v1

Scope: the Cirvo backend as planned in `BACKEND_ROADMAP.md` (API, World Server, Worker, PostgreSQL, Redis, LiveKit, object storage, Google Drive, SMS/email providers, Stripe).
Method: STRIDE per trust boundary. Each threat maps to a **control** and the **test** that proves it (security suite = `tests/Cirvo.SecurityTests`, isolation suite = `tests/Cirvo.TenantIsolationTests`). Review at every phase exit and after any architecture change.

## 1. Assets
| Asset | Why it matters |
|---|---|
| Tenant data (members, schedules, attendance, reports) | Cross-tenant leakage is the top business risk (SRS section 11) |
| Attendance records and adjustments | Integrity: used for grading/payment-like decisions; must be append-only and auditable |
| Credentials, sessions, OTPs, access-link tokens | Account takeover and unauthorized room entry |
| Recordings (video/audio of people) and Drive OAuth tokens | Privacy; access to customers' Drive |
| Phone numbers (PII) | Enumeration, spam, privacy |
| Billing data and webhooks | Fraud, entitlement bypass |
| Platform super-admin capability | Cross-tenant power; must be reason-required and audited |

## 2. Actors
Anonymous internet user, guest (link holder), student, mentor, org admin, platform super admin, malicious tenant, compromised dependency/CI, malicious or curious insider, external providers (SMS, Google, Stripe, LiveKit).

## 3. Trust boundaries and data flows
```
Browser/App --TLS--> [Edge: WAF, rate limit] --> API (JWT, tenant ctx) --> PostgreSQL (RLS, cirvo_app)
                                         |--> Redis (presence, streams, cache, rate limits)
Browser/App --WSS--> World Server --> Redis (state, streams) --> Worker (attendance fold)
Browser <-WebRTC-> LiveKit (SFU) --Egress--> Object storage --> Worker --> Google Drive
Webhooks (LiveKit, Stripe) --> API (signature + idempotency) --> Wolverine inbox
API/Worker --> SMS / Email providers
Super admin --> API platform scope (audited, reason-required)
```

## 4. Threats and controls
Legend: **S**poofing, **T**ampering, **R**epudiation, **I**nformation disclosure, **D**enial of service, **E**levation of privilege.

| ID | STRIDE | Boundary | Threat | Control | Verification |
|---|---|---|---|---|---|
| T-01 | I | API / DB | Tenant A reads tenant B data by guessing ids (IDOR/BOLA) | Tenant from the authenticated session only; EF global filter; forced RLS with non-owner role; composite keys with `tenant_id`; 404 not 403 for foreign ids | Isolation suite (HTTP IDOR sweep, RLS SQL tests, mutation guard) |
| T-02 | I | DB / pooling | Tenant context leaks to the next request over a pooled connection | `set_config(..., true)` per transaction; fail closed when unset | Pooled-connection and PgBouncer leak tests (spike S-02) |
| T-03 | S | Login | Credential stuffing, brute force, phone enumeration | Generic login error, constant-time compare with dummy hash, per-phone/IP/device limits, Turnstile after N failures | Security suite: timing equalization, enumeration, lockout |
| T-04 | S | OTP/SMS | OTP guessing; SMS pumping (cost abuse) | 6 digits, 5 min TTL, single use, 5 attempts, resend cooldown, per-number/device/IP/global caps, country allow-list, circuit breaker | Security suite OTP tests; cost dashboard alerts |
| T-05 | S/E | Tokens | Stolen refresh token reuse | Rotating refresh tokens with family tracking; reuse revokes family; hashed at rest; revoke-all on password change | Security suite refresh-reuse test |
| T-06 | E | Authorization | Privilege escalation (student calls admin endpoints; mass assignment of `Role`/`TenantId`) | Permission policies on every endpoint; DTO-only binding; authorization matrix as code | Authorization-matrix and over-posting tests (CI fails for unregistered endpoints) |
| T-07 | E | Platform admin | Super admin abuses cross-tenant access | `platform:*` scope separate; reason required; every access audited; no impersonation | Audit tests; isolation suite platform-scope tests |
| T-08 | S/E | Access links | Link guessing, replay, guest gaining member rights | 256-bit tokens, only SHA-256 stored, atomic single-use, expiry, caps, guest identity separate, private link still needs membership | Access-link security tests |
| T-09 | T | Attendance | Client forges join/heartbeat; edits history | Server timestamps authoritative; append-only events (no UPDATE/DELETE grants); adjustments need reason and keep originals | Calculator property tests; DB privilege test |
| T-10 | T | World Server | Speed-hack/teleport/enter restricted room | Server-authoritative movement, collision and room ACL, message rate limits | Real-time security tests |
| T-11 | R | Audit | Admin denies a change; log tampering | Immutable audit table (no UPDATE/DELETE for app role), before/after, actor, correlation id | Audit immutability test |
| T-12 | I | Recordings | Unauthorized recording access or public Drive link | `recordings.view` permission and cohort rules, short-lived signed URLs, access log, never public by default, consent stored | Recording access tests |
| T-13 | I | Drive tokens | OAuth refresh token theft from DB | Encrypted at rest (Data Protection/KMS), minimal scope, revoke on disconnect | Secrets/crypto test: no plaintext in DB |
| T-14 | T | Webhooks | Forged or replayed LiveKit/Stripe events | Signature verification, timestamp tolerance, inbox dedupe on event id | Webhook tests (invalid signature, replay, duplicate) |
| T-15 | I | Logs/errors | Secrets, tokens or PII in logs and error bodies | Log scrubber, ProblemDetails without internals, tokens never logged | Error-handling and log tests |
| T-16 | T | Input | SQL injection, XSS, CSV/formula injection in exports | Parameterized EF only, output encoding, `=,+,-,@` neutralization in CSV | Injection payload tests on all string params |
| T-17 | I | SSRF | Webhook-out/asset URLs hit internal metadata endpoints | Block private/link-local ranges, DNS-rebinding guard, host allow-list | SSRF tests |
| T-18 | D | API | Request floods; noisy tenant starves others | Per-IP/user/tenant rate limits, request size/time limits, bounded queues, per-tenant fairness | Noisy-neighbour load scenario; rate-limit tests |
| T-19 | D | World/Redis | Message flood or connection storm | Token bucket per connection, graceful 429/disconnect, reconnect-storm tests | Spike/stress campaign |
| T-20 | D | Providers | SMS, Drive, LiveKit outage cascades | Timeouts, Polly circuit breakers, password login keeps working without SMS, retries with backoff | Chaos/failure tests (Phase 13) |
| T-21 | T | Supply chain | Malicious or vulnerable dependency; compromised CI | Central package management, vulnerability gate, Dependabot, CodeQL, gitleaks, Trivy, SBOM, signed/provenance images, least-privilege workflows | CI supply-chain job |
| T-22 | I | Secrets | Secret committed or baked into image | Secret manager and environment variables only; gitleaks; no secrets in appsettings | `ConfigurationSecurityTests`, gitleaks |
| T-23 | E | Operations | Hangfire dashboard, Scalar or health endpoints exposed in prod | Dashboard behind admin auth + IP allow-list; Scalar dev/staging only | Security suite: not reachable unauthenticated |
| T-24 | S | Registration | Fake company registrations, spam, enumeration of existing phones | Rate limit, CAPTCHA, phone dedupe with neutral responses, human review queue | Security suite registration tests |
| T-25 | I | Exports | Over-broad export, PII leak | Role/cohort scoped server-side, export logged, signed expiring links (24 h) | Authorization matrix + export tests |

## 5. Residual risks accepted for the pilot
- Metadata about a tenant's existence cannot be fully hidden from platform staff (mitigated by audit and reason-required access).
- WebRTC media confidentiality relies on LiveKit's DTLS-SRTP; end-to-end encryption is out of scope.
- SMS is a weak channel (SIM swap); two-step verification is deferred ("Soon" in design).

## 6. Review log
| Date | Reviewer | Scope | Notes |
|---|---|---|---|
| 2026-12-19 | Backend (initial) | Roadmap v2 | Baseline v1 created in Phase 0 |
