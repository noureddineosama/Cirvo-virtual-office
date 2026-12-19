# Design Hand-off Gate

Source: `FIGMA_BUSINESS_AUDIT.md` section 8-B (contradictions) and 8-C (missing screens).
**Gate rule:** Phase 3b cannot start until the **registration / approval flow** and the **super-admin review queue** have agreed screens.
Send this list to design; record the owner and answer date here.

## Blocking Phase 3b (must be resolved first)
| # | Missing screen / state | Why the backend needs it | Design owner | Status |
|---|---|---|---|---|
| H-01 | Request-submitted confirmation (the missing "authentication 3") | Defines the neutral response of `POST /public/company-registrations` | TBD | Open |
| H-02 | Super-admin console: organization approval queue (list, filters, detail, approve, reject with reason) | Defines review API, statuses, audit | TBD | Open |
| H-03 | Pending / rejected sign-in notices (after valid credentials only) | Login result states (ADR-008) | TBD | Open |
| H-04 | Accept-invitation page (name, phone, password) and invalid/expired link page | Invitation acceptance contract; one neutral invalid-link payload | TBD | Open |
| H-05 | Team management and mentor assignment | Team/cohort model and permissions | TBD | Open |

## Needed before the phase that consumes them
| # | Item | Needed by | Status |
|---|---|---|---|
| H-06 | Correction-request inbox, adjust modal, recording-consent prompt | P6 / P10 | Open |
| H-07 | Guest entry + host approval, invalid/expired access link | P4 | Open |
| H-08 | Room/map editor, access denied / connection lost, in-room meeting controls | P4 / P8 | Open |
| H-09 | Session details, schedule create/edit panel, notification center | P5 / P12b | Open |
| H-10 | Profile + sessions/devices page, logout, empty/loading/error states | P2 | Open |
| H-11 | Arabic/RTL variants, 2FA screens | P12b | Open |

## Contradictions design must correct (audit section 8-B)
| # | Contradiction | Backend assumption until answered |
|---|---|---|
| C-01 | Password: 12+ chars (Security page) vs 8 (reset screen) | Min 12, configurable |
| C-02 | OTP: 4 digits (UI) vs 6 (wireframe) | 6 digits, 5 min TTL |
| C-03 | Academy "unlimited members" vs Billing seats 46/60 | Seat cap exists; decide wording |
| C-04 | Pricing matrix "Not listed" cells (CSV export, guest links) | CSV export everywhere |
| C-05 | Security page "retention deleted automatically" vs "custom retention = Institution only" | Default retention for all plans, "custom" = configurable |
| C-06 | Upload status "Queued" (UI) vs "Pending" (dialog) | One enum: Queued |
| C-07 | Wireframes target Kuwait; final UI targets Egypt | Egypt wins |
| C-08 | Drive folder path stops at Year/Month vs Home copy "Team/Session" | Org/Year/Month |
| C-09 | Three verbs for corrections (Adjust / Request edit / Request review) | One `CorrectionRequest` model, role-specific labels |
| C-10 | Home-page claims (120+ orgs, 9,000+ users, 4.2M hours, 99.9% uptime) | Remove or make real |
| C-11 | Inconsistent sample data (names, dates, time zones) | Do not derive rules from sample numbers |
