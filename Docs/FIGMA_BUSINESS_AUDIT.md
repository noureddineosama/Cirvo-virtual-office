# Cirvo — Figma Business-Logic Audit

> **Source:** Figma file `cirvo (Copy)` (key `pttSV8L10PqWSlHQv2fgiX`), pages **ux**, **ui kit**, **Ui**.
> **Purpose:** understand the full business logic behind the designs, find gaps/contradictions, and translate them into backend requirements.
> **Companion docs:** `FIGMA_FULL_CONTENT_INVENTORY.md` (verbatim text of every screen, ui-kit components, wireframes, prototype links) · `Virtual_Office_SaaS_SRS_v1.pdf` (SRS) · `BACKEND_ROADMAP.md` (backend plan).
> **Method:** layer/text extraction through the Figma MCP (all 61 frames on the *Ui* page), design-context extraction for the marketing pages, and visual reading of the *ux* case-study slides and flow map. Everything below is **what the design shows**. Items marked **(inferred)** are my interpretation; items marked **(not seen)** could not be read.

---

## 0. Coverage — verified complete (second pass)

**How completeness was verified:** the whole file was downloaded through the Figma REST API (264 MB JSON) and walked node by node, then compared with what had been read. The verbatim text of everything is in **`FIGMA_FULL_CONTENT_INVENTORY.md`**.

| Page | What it contains | Size | Read? |
|---|---|---|---|
| **ux** | 17 image layers: 1 logo artwork + **16 case-study slides** (0 text layers) | 18 nodes | ✅ All 16 slides + logo read visually. The 30 wireframes were exported at full resolution and transcribed |
| **Ui** | **61 top-level frames**: 7 website pages · 8 auth screens · 5 section-label frames · 40 app screens + 1 button instance | 20,203 nodes · **5,048 text layers** | ✅ **Every text layer** (visible and hidden states) extracted verbatim |
| **ui kit** | Design-system documentation, **2,184 component sets**, 19,571 components, 115 styles, icon library (33 categories) | 146,733 nodes · 10,267 text layers | ✅ Tokens, documentation, all non-icon component sets and their variant states. ⚪ Icon glyph names intentionally not transcribed (no business logic) |
| Prototype links | 66 click-navigation links between frames (+ state-change variants) | — | ✅ Extracted |
| Figma comments | — | **0 comments** | ✅ None exist |
| Variables / dev resources | Local-variables API is Enterprise-only | — | ⚠️ Tokens read from the documentation frame instead |
| Motion/animation | Hero previews animate (pulse rings, avatar movement) | — | ⚪ Not read — decorative, no business rules |

**What the second pass added that the first pass missed:** concrete **settings values** (timezone Africa/Cairo, **grace 10 min, heartbeat every 30 s, minimum attendance 80 %**), the **access-link creation form**, **bulk SMS invitations**, **"Revoke sessions"** per member, upload state **"Queued"**, student-list statuses (**On track / Watching / Below min. / Under review**), KPI definitions on every dashboard, **wireframe-only screens** (Super Admin dashboard, organizations table, plans & global settings, recording consent, access denied/connection lost, session details, attendance correction), and several new contradictions (§8-B items 1g–1n).

**Intentionally not claimed:** the 2D map artwork (graphics) and visual styling per component (design-to-code concern, not business logic).

**Product name:** the design calls it **Cirvo** (cirvo.app). The SRS says "Virtual Office SaaS". Your repo is `cirvo-virtual-office` / roadmap says "Cirvo". → **Naming must be decided** (see §14).

---

## 1. What the product is

**One sentence (from the design):** *"A virtual office where mentors and students move, talk and meet in one shared space — while every arrival, late minute and connected hour is measured and reported."*

- **Model:** B2B SaaS, web only, sold per seat. Target customers: bootcamps, academies, training centers, remote teams.
- **Market signals in the design:** Egypt first — phone code **+20**, **Africa/Cairo** timezone, **Cairo, Egypt** office, support **Sun–Thu 9–6**, **Arabic interface toggle**, weekly calendar that **starts on Saturday** (Sat 28 … Fri 4), currency **USD**.
- **Core value proposition:** attendance you can *explain* — clear rules, grace period, verification window, audit log — produced automatically from real presence in the virtual office, plus automatic recording upload to Google Drive.
- **Competitors named:** Gather, Kumospace, SpatialChat. Claimed gaps they leave: meeting recording, attendance reports, Google Drive recording workflow, organization-specific roles.

---

## 2. Roles and what each can do (as designed)

| Role | Appears in UI? | Capabilities shown in the design |
|---|---|---|
| **Platform Super Admin** | ❌ **No UI screens** (only wireframes 09–11 and IA) | Platform overview, manage organizations, usage & analytics, system health, global settings, audit logs, plans & subscriptions (P1). **Must also approve company registrations (see §3.1)** — not drawn anywhere. |
| **Organization Admin** | ✅ Full dashboard | Members & invitations, teams, students, rooms, schedules, attendance, corrections, reports/CSV, recordings, Google Drive, access links, audit log, plan & billing, preferences, messages |
| **Senior / Mentor** | ✅ | Own dashboard, own schedule, own sessions (host), students' attendance (read; **request** a change), recordings (when org allows), messages, virtual office |
| **Student / Member** | ✅ | Own dashboard, own schedule, own attendance (calendar + **request a review** with reason), recordings from their sessions, messages, virtual office |
| **Guest** | ⚠️ Wireframe only (08 *Guest entry & approval*) | Limited room/time/features via a guest link; may need host approval; never gets student/mentor identity |

Rules stated verbatim in the design:
- *"Permissions are checked on the server for every request — hiding a button is never the security."*
- *"Organization admin: … for their own organization only."* · *"Super admin … Customer content access is audited."*
- *"A guest can never act as a student or mentor."*

---

## 3. End-to-end business flows

### 3.1 Company onboarding (⚠️ **new vs SRS — big**)
1. Visitor opens the website → **Start free / Start 14-day trial / Create your office** → **Register your company** (`authentication 2`).
2. Form fields: **Company name, Your full name, Phone (+country), Password, Confirm password, Number of students (band, e.g. "21–50"), Agree to Terms & Privacy** → button **Send request**.
3. Copy on screen: *"Send a request. **Once an admin approves it**, you can sign in and create accounts for your students."*
4. The request is reviewed by a **platform admin**. Until then, sign-in shows: *"{Company} is still waiting for admin approval. You can sign in as soon as it's approved."* (`authentication 4`).
5. If rejected: *"{Company}'s registration wasn't approved: We couldn't verify the company. Contact support if you think this is a mistake."* (`authentication 5`).
6. After approval the first user becomes **Organization Admin**; plan starts as **Starter** (free) or a **14-day trial** (Home page: *"14 days free. No card."*; Billing screen: *"You're on the Academy trial. 9 days left. Then $8 per seat per month."*).

> **Backend impact:** `CompanyRegistrationRequest` (status Pending / Approved / Rejected + reason, reviewer, timestamps), super-admin review queue + notifications (SMS/email) to the applicant, organization created **only on approval**, number-of-students band stored (feeds sales/plan suggestion). **No design exists for the super-admin approval screen or the "request sent" confirmation** (numbering skips `authentication 3`).

### 3.2 Who creates accounts
- **Students do not register.** Sign-in screen: *"Students don't register. Sign in with the account your company created for you."*
- Admin invites members from **Members → Invite members**: *"They'll get an SMS invite to join {Org}."* Members list has a **Pending invites** tab.
- Wireframes add: *Accept invitation*, *Invalid or expired link*. (No UI designs for them.)

### 3.3 Sign-in and password recovery
- **Phone + password** (country-code picker, default +20). Links: *Forgot password?*, *Register your company*.
- **Forgot password:** enter phone → receive OTP (UI shows **4 boxes**) → *Resend* → set + confirm new password → *"Password reset"* success → back to sign-in.
- After sign-in the system **identifies the role** and routes: Super/Org Admin → admin dashboard; Mentor/Student → their dashboard (flow map section A/C).

### 3.4 Scheduling
- **Weekly calendar** (week starts **Saturday**), filters **Everyone / Mentors / Students**.
- Session kinds seen: **cohort sessions** (Frontend 9–1, Backend 10–2, UI/UX studio 1–5, Evening track 6–10), **Office hours** (marked *optional* on the mentor view), **Project review**, **Extra session**, **Public holiday**.
- Each block shows **start–end** and **"10 min grace"**.
- **New schedule** panel: *"Repeats every week until you change it."* Recurring vs one-off; timezone + grace; assign mentors and students; save & publish.
- Changes: **holiday/leave**, **extra session**, **other exception / future schedule edit** → *"Save change and audit log."*
- Rule on screen: *"Recurring weekly sessions in Africa/Cairo. **Changes apply forward; past reports keep their original policy.**"*
- Members get a notification when their schedule changes (*"You'll get a notification if anything changes."*).

### 3.5 Attendance (the heart of the product)
Rules the design states explicitly:

| Rule | Where stated |
|---|---|
| **A schedule alone never marks someone present.** Presence only comes from a **verified join**. | Home FAQ |
| **Counted lateness = first join − scheduled start − grace** (never negative). Example: start 6:00 PM, grace 10, join 6:15 → *"Raw lateness 15 min − grace 10 min = 5 counted minutes → Late."* | Home page |
| **Six statuses:** On time · Late · Absent · Partial · Excused · Pending review | Home, flow map, CSV (`ontime, late, absent, partial, excused, pending`) |
| **Statuses are final only after each session and its verification window end.** Example: *"No join yet · window ends 10:30 PM"* (session ends 10 PM → window +30 min, **(inferred)**). | Attendance screens |
| **Reconnects never double-count** across tabs or devices; disconnected time kept separate. | Home, Feature |
| **Connected time ≠ productive time.** Connected, **idle**, and **audio/video** time are separate columns. | About, Dashboard note: *"Connected time shows time connected to the office, not productive work."* |
| **Every correction needs a reason** and is audit-logged with actor and time. | Home, Audit log |
| **Events collected:** join, heartbeat, disconnect, reconnect, leave (+ optional **breaks**) | Flow map section E |
| Status derivation (flow map): **window ended → Absent; within grace → On time; after grace → Late; incomplete → Partial; approved exception → Excused; needs verification → Pending review** | Flow map E |
| Left early shows as **Partial** (*"Left 1h 40m early"*) and a **Left early** report column | Overview, Reports |
| **Minimum attendance** policy exists (*"74% attendance, below the minimum"*) → drives mentor follow-up lists | Mentor home |

**Corrections — two paths (design is richer than SRS):**
1. **Admin edits directly** with reason (audit: *"Mona Adel edited Youssef Kamal's attendance — Late → Excused — Reason: internet outage, ticket #4471"*).
2. **Mentor/Student request a review** with a reason → goes to the admin queue (*"Admins make changes; you can request one with a reason."* / *"If a status looks wrong, request a review with a reason and it goes to the admin."*). Admin dashboard has a **"Needs your review"** list (Pending review, Partial, Late with *"asked for correction"*, Absent) and a nav badge (**Attendance 4**).

### 3.6 Reports and exports
- Reports page: **Daily / Weekly / Monthly**; charts *Scheduled hours vs verified connected hours* and *Punctuality trend*; **By member** table: Role · Sessions (e.g. 19/20) · Punctuality % · Avg lateness · Connected / scheduled (e.g. 74h/80h) · Left early.
- **Email schedule** ("Send this report automatically") and **Daily email summary** (*"8:00 AM to 3 recipients"*).
- **CSV export**: dialog titled *"CSV ready — Copy it into a spreadsheet. **Respects your role and timezone.**"* Columns: `member, team, scheduled_start, first_join, counted_lateness_min, connected_min, disconnects, status`.
- Filters on Today's attendance: **date, team, role, status**.

### 3.7 Virtual office (world)
- 2D map; **WASD or click to move**, drag to rotate, scroll to zoom (so the map is **pseudo-3D/isometric**, not flat), **Reset view**, **Invite**, **Online · N** list with **where each person is** (Studio A, Lounge, Mentor desks, Focus room, Lobby), **Leave**.
- Header: *"{Workspace} · walk close to someone to start talking"* → **proximity audio**; video, screen share, collaboration.
- Flow rules: movement allowed? (else **prevent restricted movement**) → enter room? → **room permission granted?** (else **Access denied**) → choose interaction → **check feature permissions** (allowed → continue; not allowed → **disable restricted feature**) → connection lost? **Reconnect** or leave.
- Presence states in UI: **Online · Away · Offline · In a meeting / In a conversation · Available** — **presence is separate from attendance status.**
- Rooms seen: **Reception, Studio A, Focus room, Lounge, Mentor desks, Guest booth, Lobby**, with live **"N inside"** counts.
- Room settings (per room): **Private room · Allow guests · Microphone · Camera · Screen share · Recording allowed**; **New room → "Draw it on the map after creating."** Banner: *"room access is enforced by the server."*
- Sessions feed attendance and recording (flow map links D → E and D → G).

### 3.8 Recording → Google Drive
1. **Authorized host** starts recording → participants see a **recording notice and give consent** (*Recording consent notice — shown to everyone when a recording starts*, an org setting). If consent not obtained → **no recording**.
2. Recording finalizes. If **Drive not connected** → admin connects Drive and **chooses destination folder**.
3. Upload runs in background. Folder path shown: **`Cirvo Recordings / {Organization} / 2026 / 12`** (Home page says `Organization / Year / Month / Team / Session`).
4. **Upload states in UI:** **Uploaded**, **Uploading (64%)**, **Retrying — "Attempt 2 of 5, next in 30s"**, **Failed — "Drive storage is full. Free up space, then retry."** (+ **Retry**), and **Pending** when Drive is disconnected.
5. **Disconnect Google Drive?** dialog: *"New recordings will wait as **Pending** until you reconnect. Files already in Drive stay there."*
6. Failed uploads **alert an admin** with a safe retry; links **private by default**; only authorized users view recordings (students see recordings from their sessions; mentors only *"when your organization allows it"*).
7. Table columns: Session · Host · Duration · Size · Upload status.

### 3.9 Access links (four types)

| Type | URL pattern in UI | Behavior shown |
|---|---|---|
| **Private workspace link** | `cirvo.app/w/…` | *Still needs sign-in and membership*; never expires (example) |
| **Public guest link** | `cirvo.app/g/…` | Expiry, **participant cap** (e.g. 7 / 20), **host approval**, limited permissions |
| **Member invitation** | `cirvo.app/i/…` | For a **pending, approved member**; usage 0 / 1 |
| **Passwordless link** | `cirvo.app/p/…` | **Single use**, **bound to one person**, **15 minutes** |

Table columns: Link · Type · Destination · Expires · Usage · Status (+ revoke). Guest flow (flow map): open public link → valid? → **enter guest name** → approval required? → **host approves?** → **assign limited guest permissions** → guest workspace. Invalid/expired/revoked → *Invalid link* → *Access denied*.

### 3.10 Messaging
Channels (`# general`, `Frontend`, `Mentors`) and **direct messages**, timestamps, unread badge (**Message 3**). Marked **P1** in the SRS/IA but **already drawn for every role** → confirm scope.

### 3.11 Organization settings ("Preferences")
- **Attendance policy:** time zone (Africa/Cairo), **grace period 10 min**, **heartbeat every 30 s**, **minimum attendance 80 %** (full values in §3.15; the **verification window length is still not shown anywhere**), **Track idle time separately** (*"Shown as idle, not absent"*), **Allow breaks** (*"Members can start and end a break"*), **Lateness alerts for mentors**, **Daily email summary**, **Recording consent notice**.
- **Appearance & security:** **Dark mode**, **Arabic interface**, **Two-step verification — "Soon"**.
- **Danger zone:** **"Delete attendance data older than one year"** — *"This can't be undone, and it's recorded in the audit log."*

### 3.12 Audit log
*"Append-only. Shows who changed what, when, and why."* Events visible: attendance edit (before → after + reason), recording started, schedule changed (18:00–22:00 → 17:30–21:30), Google Drive reconnected, role change (Student → Mentor), guest link expired, **revoke a user's sessions on all devices** (reason: *phone changed*).

### 3.13 Plan & billing (Pricing page, read in full)
Billing toggle: **Monthly | Yearly · 2 months free**. Every plan includes **virtual office, attendance tracking and audit log**. Academy is badged **"Most teams"**.

| Feature | Starter | Academy | Institution |
|---|---|---|---|
| Price | **$0** / seat / month | **$8** / seat / month | **$14** / seat / month |
| Members | Up to **15** | Unlimited | Unlimited |
| Workspaces | **1** | **5** | **5** |
| Rooms | **4** | Unlimited | Unlimited |
| Attendance reports | **Daily** | **Weekly & monthly** | Weekly & monthly |
| CSV export | Included | *Not listed* | *Not listed* |
| Google Drive recordings | *Not listed* | Included | Included |
| Guest & passwordless links | *Not listed* | Included | Included |
| Custom retention policies | — | — | **Included** |
| Advanced analytics | — | — | **Included** |
| Dedicated support | — | — | **Included** |
| CTA | Start free | Start 14-day trial | **Talks to sales** |

Footnote on the page: *"'Not listed' means the current plan description does not specify that feature."* → the designers themselves flag these cells as **undecided**.

**Entitlements implied for the backend:** `max_members`, `max_workspaces`, `max_rooms`, report granularity (daily vs weekly/monthly), `csv_export`, `drive_recordings`, `guest_links`, `custom_retention`, `advanced_analytics`, `priority_support`, plus billing interval (monthly / yearly with 2 months free).

### 3.14 Security & privacy promises (Security page — each one becomes a backend requirement)
| Promise on the page | Requirement |
|---|---|
| *"Every request checks the organization on the server. Guessing a record ID shows nothing."* | Tenant isolation + IDOR tests (already in the roadmap) |
| *"Every action is checked by role."* | Server-side permission checks |
| *"Immutable audit log — nobody can edit"*; changes to attendance, roles, links logged with who, when, why | Append-only audit table, DB role without UPDATE/DELETE |
| *"Files go to your organization's folder, private links by default."* | Per-org Drive folder, no public links |
| **"12+ character passwords"** | **Password policy: min length 12** (the register form must enforce it) |
| **"One-time SMS reset codes that expire in 5 minutes"** | OTP TTL = **5 min**, single use |
| *"Choose how long data stays; it is deleted automatically and logged."* | Retention policies + deletion job + audit |
| **"Encryption in transit (TLS 1.2+) and at rest"** | TLS policy; encrypted storage / encrypted tokens |
| *"Passwords stored with a strong hash, never as text"* | Argon2id |
| **"One sign-in error for a wrong number or wrong password"** | Generic login error (no enumeration) |
| **"Attempt limits per number and per device"** | Rate limits keyed by phone **and** device/IP |
| **"Sessions revoked on every device when a password changes"** | Revoke all refresh tokens on reset/change |
| *"Any staff access to customer data is logged"* | Audited platform-admin access with reason |
| Vulnerability reports → **security@cirvo.app**, response within **48 hours** | Operational/SLA commitment |

Billing screen: **Usage this month** — Seats **46 / 60**, Spaces **2 / 5**, Recording storage **38 GB / 100 GB**, Guest minutes **1,240 / 5,000**; **Invoices** table (Month · Plan · Amount · Status); trial banner with days left.

---

### 3.15 Policy values and settings (Preferences screen — now fully visible)
| Setting | Value shown | Meaning / backend field |
|---|---|---|
| Time zone | **Africa/Cairo (UTC+2)** | `organization.timezone` (IANA) — used for schedule evaluation and display |
| Grace period (min) | **10** | `attendance_policy.grace_minutes` (default; also overridable per schedule — schedule form has its own *Grace period (min)*) |
| **Heartbeat every (sec)** | **30** | `attendance_policy.heartbeat_seconds` → World Server sends a presence heartbeat every 30 s; defines the unit of "confirmed connected time" and the disconnect-detection window |
| **Minimum attendance** | **80 %** | `attendance_policy.min_attendance_pct` → flags students "Below min." / "Below minimum" and feeds mentor follow-up lists |
| Recording consent notice | on/off | Show consent dialog to everyone when a recording starts |
| Track idle time separately | on/off | *"Shown as idle, not absent"* |
| Allow breaks | on/off | *"Members can start and end a break"* |
| Daily email summary | **8:00 AM to 3 recipients** | `report_schedule`: time, recipients, frequency |
| Lateness alerts for mentors | on/off | Notify mentor when a student is late |
| Dark mode / Arabic interface | per user or org (unclear) | **Needs a decision: org-level or user-level preference?** |
| Two-step verification | **"Soon"** | Out of MVP |
| Danger zone | **Delete data** — *"Delete attendance data older than one year"* | Irreversible, audit-logged (see contradiction 4) |

A **Save change** button commits the form (prototype navigates after save). Same screen is available to Mentor and Student frames in the file — **only Admin should be able to edit** (the Mentor/Student copies are presumably read-only/hidden; unspecified).

### 3.16 What each dashboard number means
| Screen | KPI | Notes |
|---|---|---|
| Admin overview | **Present now** "of 14 expected" · **On time** (▲ 6 %) · **Late** · **Absent** ("final after window") · **Pending review** ("needs a decision") | "Expected" = members with a scheduled session today |
| Admin → **Student** page | **Total students 32** · **Avg. attendance 88 %** (▲ 4 this month, *Minimum 80 %*) · **Below minimum 4** (*Need follow-up*) · **Late arrivals this week 11** (▼ 3 vs last week) | Row status: **On track · Watching · Below min. · Under review**; row detail panel: Joined date, Last seen, Attendance %, Connected hours, Late count, "Last 4 weeks" bars (On time/Late/Absent), **Open student report**, **Send message**; filters by cohort/team + search; **Invite students**, **CSV export** |
| Admin → **Access link** | **Active links 3 · Guests this month 27 · Revoked links 4** | Link statuses: **Active · Used · Expired · Revoked**; actions: **Revoke**, **Create link** |
| Admin → **Today's attendance** | Counters per status (On time 6 · Late 4 · Absent 1 …) + table with per-row **Adjust** | Columns: Member · Team · Scheduled · First join · **Counted lateness** · Connected · Disconnects · Status. Button **"Export CV"** (typo for CSV) opens the CSV preview with **Copy CSV** and **Close** |
| Admin → **Members** | "46 members across 3 teams"; tabs All · Mentors · Students · **Pending invites**; Membership **Active / Invite pending**; per-row **Revoke sessions** | **Invite member** modal: *"Phone numbers, one per line"*, **Team**, **Role**, **Send invitation** (bulk SMS invite) |
| Admin → **Rooms** | Cards with **visibility badge: Public · Members only · Private, invite only · Guests allowed**, "N inside" + avatar stack, **go to room**, **Access rules** | **New room** modal: Room name, Privacy → *"Draw it on the map after creating."*; **Access rules** modal: Private room, Allow guests, Microphone, Camera, Screen share, Recording allowed → **Save rules** |
| Admin → **Recording** | Drive card: account email → folder path, **Change folder**, **Disconnect**, status **Connected** | Rows: **Open in Drive** (Uploaded) · progress **64 %** (Uploading) · **Retrying** "Attempt 2 of 5, next in 30s" · **Failed** + **Retry upload** + reason · **Queued** |
| Admin → **Plan & Billing** | Seats 46/60, Spaces 2/5, Recording storage 38/100 GB, Guest minutes 1,240/5,000; **Add payment method**, **Compare plans**; invoices with **PDF** download; statuses **Trial / Paid** | |
| Admin → **Reports** | "By member" table + **Email schedule** modal: **Frequency**, **Recipients** (comma-separated), **Schedule report / Close** | Metrics: sessions x/y, punctuality %, avg lateness, connected/scheduled hours, left-early count |
| Admin → **Schedules** | **New schedule** side panel: Members or team, Start/End, Days (Sat–Fri chips), Grace period (min), Timezone, *"Repeats every week until you change it."*, **Cancel / Create Schedule** | Calendar blocks show title, hours, grace |
| **Mentor home** | **Students present now 5 of 8 · Late today 2 (After grace) · Your attendance this month 96 % (Minimum 80 %) · This week's recordings 3 (Uploaded to Drive)** | **Join session**, **view students**; follow-up list rows with badges **Late / Below minimum / Under review** |
| **Mentor → My sessions** | Tabs This week · Next week · Past; row status **Done · Today · Upcoming**; buttons **Join / Details / Recording** | "8 of 8 attended", "3 students joined", "8 expected" |
| **Mentor → Student attendance** | **Present 5 · Late 2 · Absent 1 · Avg. connected 3h 12m (of 8)** | Per-row **Request edit** (mentors cannot edit directly) + **Export CV** |
| **Student home** | **My attendance rate 92 % (Above the 80 % minimum) · Times late 2 · Connected hours 71h (of 76h scheduled) · Sessions left this week 3** | **Enter the office**, "From your mentor" note, "New recordings" with **watch** |
| **Student → My attendance** | **Attendance rate 92 % · On time 17 · Late 2 · Absent 1 · Excused**; calendar + **Request review** | A request shows **"Review request sent"** on the session row; statuses **Late 2 min / Partial / Absent / Excused** |
| Messages | Channels (# general, Frontend, Mentors) + DMs, **Write a message / Send** | Same screen for all roles |
| Virtual office | **Reset view · Invite · Online · 14 · You are in {room} · Leave**; **Create access link** side panel (**Type, Room, Expires, Participant cap, Host approval, Microphone, Camera, Screen share, Chat; Cancel / Create link**) with note *"Guests never get a student or mentor identity."* | Access links are created **from inside the world** by hosts/admins too (Admin → Access Link → *Create link* navigates here) |

### 3.17 Screens that exist only as wireframes (no final UI) — their rules still apply
- **Welcome / access method** (log in · invitation · private link · guest), **Accept invitation** (name, phone, password → create account & join), **Invalid or expired link**, **Guest entry & approval** ("Request to join" → "Waiting for the host…").
- **Super Admin dashboard:** Organizations 128 · Active users 9,420 · Live sessions 312 · System health 99.9 %; **System status** tiles for **API, Media servers, Recording upload, Storage** (Healthy/Degraded); recently added organizations.
- **Manage organizations:** table *Organization · Plan · Members · Created · Status (Active/Trial/Suspended) · View/Edit*; plan/status filters; **+ New organization**.
- **Plans & global settings:** plan cards and **Global settings: Default language · Recording retention (90 days) · Session timeout (30 minutes)**.
- **Session details:** recurring series/week, countdown, room, **grace period**, mentor, participants, **recording note ("Host may record. You'll be asked for consent.")**, **Join session / Add to calendar**.
- **Recording consent dialog:** *"This session will be recorded… saved to the organization's Google Drive and only authorized members can view it. ☐ I agree to be recorded"* → **Leave session / I agree**.
- **Access denied** (*"This room is invite-only"*) and **Connection lost** (*"Your attendance keeps counting for a short time"* → **Reconnect / Leave session**) → implies a **reconnect grace window** before "Disconnected" is recorded.
- **Attendance correction modal:** current → new status, **required reason**, *"saved in the audit log with your name and time."*
- **Organization policies:** **Approval for guests (Required/Optional) · Default role (Student)**.
- **Logout confirmation.**

---

## 4. Screen inventory (Ui page)

| Section | Screens |
|---|---|
| **Authentication (8)** | Sign in · Register company · Sign in — pending approval · Sign in — rejected · Forgot password (phone) · OTP + new password · Reset with OTP boxes (Resend) · Password reset success |
| **Web (7)** | Home · Features · About · Security *(not read)* · Contact · Help · Pricing *(not read)* |
| **Admin (≈20 distinct)** | Overview · Virtual office · Message · Today's attendance (+CSV export state) · Schedules (+New schedule) · Reports (+Email schedule) · Members (+Invite) · Student · Rooms (+New room, +Room settings) · Recording (+Disconnect Drive) · Access Link · Audit log · Plan & Billing · Preferences |
| **Mentor (≈10)** | Home · My sessions · My schedule · Student attendance · Recording · Message · Virtual office · Preferences |
| **Student (≈8)** | Home · My schedule · My attendance (calendar, review request) · Recording · Message · Virtual office · Preferences |

Sidebar structure (admin): **Overview · Virtual office · Message · Attendance › Today's attendance · Schedules · Reports · Workspace › Members · Student · Rooms · Recording · Access Link · Organization › Audit log · Plan & Billing · Preferences.** Footer: *"Google Drive connected"* status card. Top bar: global search **⌘K**, date, **Enter office** button, user chip with org name + timezone.

---

## 5. Admin dashboard — what the numbers mean
- **Present now / On time** (+ trend %), **Late**, **Absent** (*"final after window"*), **Pending review** (*"needs a decision"*) — all "of N expected today".
- **Attendance by date:** Today / Yesterday / date picker, with the late and absent members and their **mobile numbers** (so admins can call).
- **Punctuality, last 14 days:** stacked bars On time / Late / Absent.
- **Needs your review:** Pending review, Partial, Late (asked for correction), Absent.
- **Live in the office now** (who, where, state) and **Teams compared this week** (punctuality % per team).

## 6. Mentor and student experience
- **Mentor home:** next session countdown (*"in 25 min"*), room, expected students, grace; **Today's sessions**; **Students needing follow-up** (repeat lateness, below minimum attendance, requested a review).
- **My sessions:** This week / Next week / Past with **attended X of Y**, expected counts; recording available *when allowed*.
- **Student attendance (mentor):** per student first join, lateness, connected time, status — **read-only**, can request a correction.
- **Student home:** next session, today's schedule, **"From your mentor"** note (free-text announcement per session), **new recordings**, attendance summary; trust copy: *"Attendance counts from your first verified join. If your connection drops, just rejoin — time won't be counted twice."*
- **My attendance:** month calendar colored by status (Excused/Partial/Absent/Late/On time) + recent sessions list + request-review action.

---

## 7. Inferred domain model (what the backend must store)

| Entity | Evidence |
|---|---|
| `CompanyRegistrationRequest` | Register → pending → approved/rejected (+ reason) |
| `Organization` (status: Pending/Active/Rejected/Suspended/Trial) | Sign-in error states, trial banner |
| `User` (phone, password), `Membership` (role, status: Invited/Active/…) | Members list, invites |
| `Invitation` (SMS) | "They'll get an SMS invite" |
| `Team / Cohort` + **mentor assignment** | Student table: Cohort + Mentor columns |
| `Workspace`, `Room` (privacy, guests, mic, camera, screen, recording flags, capacity), `Map` | Rooms, 2D map |
| `AccessLink` (type, target, expiry, cap, usage, status, approval) + `GuestSession` | Access Link table |
| `Schedule` (recurring weekly), `ScheduledSession`, `Holiday`, `Leave`, `ExtraSession`, `Exception` | Schedules, flow B |
| `AttendancePolicy` (grace, verification window, min attendance, idle/breaks flags) with **versioning** | "past reports keep their original policy" |
| `AttendanceEvent` (join/heartbeat/disconnect/reconnect/leave/break), `AttendanceRecord` (status, counted lateness, connected/idle/AV time, disconnect count) | Reports/CSV |
| `AttendanceCorrection` + **`CorrectionRequest`** (requester, reason, status) | Mentor/student request flow |
| `Recording` (+ upload attempts, status Pending/Uploading/Retrying/Failed/Uploaded, % progress), `RecordingConsent` | Recordings screen |
| `DriveConnection` (account email, folder, status) | Drive card, disconnect dialog |
| `AuditLog` (actor, action, target, before/after, reason) | Audit screen |
| `Plan`, `Subscription` (trial days), `UsageCounters` (seats, spaces, storage GB, guest minutes), `Invoice` | Billing |
| `Message/Channel/DirectMessage` | Messages |
| `Notification` (bell, SMS, email) + `ReportSchedule` (recipients, time) | Bell icon, daily summary |
| `ContactLead` (name, org, phone, email, team size band, message) | Contact form |
| `HelpArticle`/category | Help center |
| `SessionNote` (mentor message on a session) | Student "From your mentor" |
| `PresenceState` (ephemeral, Redis) | Online/Away/In a meeting |
| `UserSession/Device` (revocable) | "revoked sessions on all devices" |

---

## 8. Gaps, contradictions and risks found

### A. Business logic missing from the SRS (must be added to the backend plan)
1. **Company registration + platform approval workflow** (§3.1) — not in SRS or the roadmap.
2. **Admin-created student accounts only** (no self-registration) + **SMS invitations**; bulk import is likely needed for 20–200 students **(inferred)**.
3. **Correction requests** from mentors/students (SRS only has admin adjustments).
4. **Minimum attendance threshold** and **verification window** as policy fields; **follow-up lists** for mentors.
5. **Optional sessions** (office hours "optional") — do they count toward attendance? **Unspecified.**
6. **Teams/cohorts + mentor assignment** as first-class concepts.
7. **Session notes/announcements** from mentor to students.
8. **Usage metering with limits**: seats, spaces, recording GB, **guest minutes** → enforcement behavior at 100% is **unspecified**.
9. **Notifications**: bell (in-app), SMS, email, **daily summary**, **lateness alerts for mentors**.
10. **Arabic UI / RTL**, Saturday week start, per-org timezone, USD currency.
11. **Global search (⌘K)** across members and sessions.

### B. Contradictions inside the design
| # | Contradiction | Recommendation |
|---|---|---|
| 1 | **Pricing page says Academy = "Unlimited members"**, but Billing shows **Seats 46 / 60** on Academy | Decide: seat **cap** or unlimited; billing is per-seat so "seats purchased" ≠ "members allowed" — clarify |
| 1b | **Pricing matrix is internally inconsistent:** CSV export is *Included* on Starter but *Not listed* on Academy/Institution (a paid plan with fewer features than free); Home page lists "Guest & passwordless links" differently from the matrix; Institution = same 5 workspaces as Academy yet "everything in Academy" | Fill the "Not listed" cells before building entitlements; likely CSV should be included everywhere |
| 1c | **Security page promises "Choose how long data stays… deleted automatically"** for everyone, but Pricing lists **Custom retention policies = Institution only** | Define a default retention for all plans; "custom" = configurable |
| 1d | **Security page: "one sign-in error for a wrong number or wrong password"** vs. sign-in screens that show **company-specific pending/rejected messages** | Pending/rejected messages only after successful phone+password check (otherwise they leak org status) |
| 1e | **Password rules conflict three ways:** Security page = **12+ characters**; final UI reset screen = **"At least 8 characters"**; wireframe = **8 chars + one number + one uppercase** | Pick one policy (recommend ≥ 12 or passphrase rule) and apply it to register, reset and admin-created accounts |
| 1f | **OTP length conflict:** final UI = **4 digits** ("We'll text you a 4-digit code"); wireframe = **6 digits**; Security page = expires in **5 min**; UI shows **"Resend in 24 s"** | Use **6 digits**, TTL 5 min, resend cooldown ~30–60 s, max attempts |
| 1g | **Wireframes target Kuwait** (+965, Asia/Kuwait, "Nova Academy") while final UI targets **Egypt** (+20, Africa/Cairo); wireframe plans **$49 / $199 / custom per month** vs final **$0 / $8 / $14 per seat** | Final UI wins; ignore wireframe prices; confirm launch market (SMS provider, currency, legal) |
| 1h | **Reconnect/disconnect timing is undefined.** Heartbeat = 30 s and "Connection lost — attendance keeps counting for a short time", but the length of that grace window is not given | Define `disconnect_grace_seconds` (e.g. 2–3 missed heartbeats) in policy |
| 1i | **"Adjust" (admin) vs "Request edit" (mentor) vs "Request review" (student)** — three different verbs for the correction flow; no screen for the review queue | Design the inbox; model `CorrectionRequest` states Pending/Approved/Rejected |
| 1j | **Upload statuses differ across screens:** Uploaded · Uploading · Retrying · Failed · **Queued** (UI) vs **Pending** (disconnect dialog) | Unify to one enum (Queued ≡ Pending?) |
| 1k | **Retry limit = 5** shown as "Attempt 2 of 5" (UI) — not stated in SRS | Make `max_upload_attempts = 5` configurable; backoff schedule not given ("next in 30 s") |
| 1l | **Settings pages exist for Mentor and Student frames** identical to Admin's | Restrict to admin; confirm what non-admins may change (language/theme only?) |
| 1m | **Guest approval is an org policy** (wireframe 17: *Approval for guests: Required*) **and a per-link toggle** (UI: *Host approval*) | Define precedence (org policy as floor, link may be stricter) |
| 1n | **Access link statuses** (Active/Used/Expired/Revoked) include **Used** (passwordless) — not an SRS state | Model `used_at` + status derivation |
| 2 | **OTP is 4 digits** in the UI; SRS requires single-use/expiring/rate-limited OTP but not length | 4 digits = 10,000 combos → weak. Recommend **6 digits** (+attempt cap); update design |
| 3 | **Sign-in error reveals the company name/status** ("Bright Academy is still waiting…") | SRS §4.1 forbids leaking org membership. Show this **only after valid phone+password**, never for unknown credentials |
| 4 | **"Delete attendance data older than one year"** vs. **"append-only / immutable"** audit & events (SRS §5, §11) | Treat as **retention policy** executed by a controlled job that writes an audit record; never ad-hoc deletes; keep aggregates |
| 5 | **Folder path** in UI stops at Year/Month; Home copy says **…/Team/Session** | Pick one; Team folder implies team name in file paths (PII/sensitivity) |
| 6 | **Messaging is P1** in SRS/IA, but drawn for all roles | Confirm MVP scope |
| 7 | **Mentor can request corrections** but wireframe shows *"Attendance correction"* as admin-only modal | Specify who can approve (admin only? the mentor of that cohort?) |
| 8 | **Super Admin has wireframes but no UI** | Needed for approvals, plans, orgs, health |
| 9 | **Two-step verification marked "Soon"** while SRS lists MFA "later" | OK — keep interface-ready, not in MVP |
| 10 | **Sample data is inconsistent** (admin "Mona Adel / Masar" vs "Sara Al-Amri / Mentorship HQ / Asia/Riyadh"; dates Nov 24 vs Dec 1 vs 21/01/2026; "Morsy/Morsi", "Ali/Aly") | Cosmetic, but **don't derive rules from sample numbers**; fix before dev handoff |
| 11 | **Home claims** (120+ orgs, 9,000+ users, 4.2M hours, 99.9 % uptime) | Marketing placeholders — **remove or make real** before launch (legal risk) |
| 12 | `authentication 3` missing (numbering jumps 2→4) | Likely a "Request sent" confirmation — design it |

### C. Screens/states missing in the UI (needed to build the product)
Super-admin console (organization approvals, plans, health, audit) · request-submitted confirmation · accept invitation · invalid/expired link · guest entry + host approval · session details · attendance correction modal (as a designed UI) · correction-request inbox · recording-consent prompt for participants · access denied / connection lost · meeting-in-room controls · room/map editor · team management & mentor assignment · schedule create/edit panel details · notification center · profile & sessions/devices page · logout · empty/loading/error states · Arabic/RTL variants · 2FA screens.

### D. Security observations from the design
- Guest links can be **public** → rate-limit, cap, approval, short TTL, no PII leakage on the redeem endpoint.
- Passwordless link is **single use, 15 min, bound to a person** → must be consumed atomically and hashed at rest (as in the roadmap).
- *"Revoke sessions on all devices"* is a visible admin action → needs a **session store** with revocation and an audit entry.
- Phone numbers are shown in lists to admins (needed for calling) → mark as **PII**, restrict by role, mask in exports where policy says so.
- CSV export **"respects your role and timezone"** → exports must be permission-scoped server-side and neutralize formula injection.

---

## 9. Impact on the backend roadmap (`BACKEND_ROADMAP.md`)

| Roadmap phase | Change required |
|---|---|
| **P2 Identity** | Add 4–6-digit OTP decision; phone-first accounts **created by admins**; org-status-aware login errors (post-credential only); device/session revocation by admin |
| **P3 Tenancy** | **Add Company Registration & Approval workflow** (new sub-phase "3b"): request, review queue, approve/reject with reason, applicant notifications, org provisioning on approval, trial start |
| **P3** | Teams/cohorts + **mentor assignment**; SMS invitations; bulk import of students (confirm) |
| **P4 Workspaces** | Room permission flags (private/guests/mic/camera/screen/recording); room capacity & live counts; map editor data model |
| **P5 Scheduling** | Optional sessions; holidays; extra sessions; **Saturday week start**; mentor notifications on change |
| **P6 Attendance** | Verification window + minimum-attendance policy; **correction requests**; idle/break flags; presence ≠ attendance |
| **P7 Reporting** | "Needs review" queue, teams compared, mentor follow-up list, email schedule, summary emails, CSV columns as designed |
| **P10 Recording** | Pending state when Drive disconnected; progress %; attempt counter "N of 5"; "Drive storage full" error mapping; student visibility rules |
| **P11 Billing** | Usage counters: seats, spaces, storage GB, **guest minutes**; trial days; plan caps; invoices; **decide behavior at limits** |
| **New** | Notifications service (in-app/SMS/email), global search, i18n (Arabic/RTL), contact-lead + help-center content API (or external CMS), super-admin console APIs |

---

## 10. Open questions for the product owner

1. **Name:** Cirvo or Cirvo (repo/roadmap)?
2. Who **approves** company registrations and **what do they verify**? SLA? Notifications to applicant by SMS or email?
3. Are **seat caps** enforced (46/60) or is Academy truly unlimited? What happens at 100% of seats / storage / guest minutes (block, warn, overage billing)?
4. Is **phone unique globally** or per organization? Can one person belong to **several organizations**?
5. **Verification window** length (30 min after session end? — the only hint is "window ends 10:30 PM" for a 10 PM session) and the **reconnect grace window** — org-configurable defaults? (Grace 10 min, heartbeat 30 s and minimum attendance 80 % are already shown in Preferences.)
6. Do **optional sessions** (office hours) affect attendance %, punctuality, or reports?
7. Who can **approve** correction requests — any admin, or the cohort's mentor?
8. **OTP length** and delivery channel (SMS only? WhatsApp?) and provider.
9. Who can **start recordings** (host = mentor only?) and can **students** see recordings of their own cohort only?
10. **Retention:** meaning of "Delete attendance data older than one year" — hard delete or archive? Default retention per plan?
11. Is **Messaging** in MVP?
12. Is the 2D world truly **isometric/3D** (drag to rotate, scroll to zoom) — affects the World Server's authoritative movement design (coordinate model, collision).
13. Marketing claims (120+ organizations etc.) — placeholder or real?
14. Fill the **"Not listed"** cells of the pricing matrix (CSV export on paid plans, guest links on Starter) — entitlements can't be coded until decided.
15. **Yearly billing ("2 months free")**: charged upfront? proration on upgrade/downgrade?
16. Is the **12+ character** password rule final, and does it apply to student accounts created by admins (initial password or SMS set-password link)?

---

## 11. Appendix — extracted reference data

**Attendance CSV schema (as designed):** `member, team, scheduled_start, first_join, counted_lateness_min, connected_min, disconnects, status` with status ∈ {`ontime`, `late`, `pending`, `excused`, `absent`, `partial`}.

**Statuses & colors in calendars:** Excused · Partial · Absent · Late · On time.

**Presence labels:** Online · Away · Offline · In a meeting · In a conversation · Available.

**Upload statuses:** Pending · Uploading (progress %) · Retrying (attempt n of 5, next in Ns) · Failed (reason + Retry) · Uploaded.

**Link types:** Private space · Public guest · Member invite · Passwordless.

**Help center categories:** Getting started · Virtual office (12) · Statuses, grace period and corrections (10) · Reports (6) · Recordings & Drive (7) · Plans, payment and seats (9) · Security & privacy (8) · Rooms/audio/video/screen sharing · Attendance & lateness · Account & billing. Most-read: *How is counted lateness calculated? · Why does a student show "Pending review"? · Connecting Google Drive and picking a folder · Creating a guest link for an outside speaker · A student forgot their password.*

**Contact form fields:** Name, Organization, Phone (+code), Email, Team size (band, "1–15"…), Message → "We reply within one business day." Support hours **Sun–Thu 9 AM–6 PM**, Cairo.

**Case-study analysis (ux page):** personas — Org Admin (primary), Senior/Mentor, Student/Member, Platform Super Admin, Guest; SWOT — Strengths: all-in-one, interactive workspace, attendance reports, multi-tenant; Weaknesses: complex UX, learning curve, technical complexity, unresolved decisions; Opportunities: remote work, online education, SaaS expansion, AI integrations; Threats: strong competitors, user resistance, infrastructure cost, security risks.
