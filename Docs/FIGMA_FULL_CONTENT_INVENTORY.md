# Cirvo — Complete Figma Content Inventory

> Generated programmatically from the Figma REST API (file `pttSV8L10PqWSlHQv2fgiX`). This is the **verbatim** text of every screen on the **Ui** page (including hidden layers/alternate states, marked ⟦hidden⟧), the prototype navigation graph, and the **ui kit** component/state catalog. Companion: `FIGMA_BUSINESS_AUDIT.md`.


---

## Application shell (sidebar/header) per role


**Admin** (from `Admin (overview)`): Dashboard · Sara Al-Amri · Enter office · Search members, sessions… · ⌘K · SA · Admin · Tuesday, November 24 · Mentorship HQ · M · Admin · Asia/Riyadh · Overview · 3 · Virtual office · Message · Attendance · Today’s attendance · 4 · Schedules · Reports · Workspace · Members · Student · Rooms · Recording · Access Link · Organization · Audit log · Plan & Billing · Preferences · Google Drive connected · Recordings upload automatically to Cirvo Recordings / Mentorship HQ.


**Mentor** (from `Virtual office`): Dashboard · Sara Al-Amri · Enter office · Search members, sessions… · ⌘K · SA · Admin · Tuesday, November 24 · Mentorship HQ · M · Mentor · Asia/Riyadh · Home · 3 · Virtual office · Message · 2 · My work · My sessions · 4 · Student attendance · Recording · My account · My attendance · Preferences · Google Drive connected · Recordings upload automatically to Cirvo Recordings / Mentorship HQ.


**Student** (from `Virtual office`): My day · Nour Khalil · Enter office · Session starts in 12 min · NK · Student · Good evening, Nour · Mentorship HQ · M · Student · Asia/Riyadh · Overview · 3 · Office · Message · 1 · My studies · My schedules · My attendance · 2 · Recording · My account · Preferences · Google Drive connected · Recordings upload automatically to Cirvo Recordings / Mentorship HQ. · Sara Al-Amri · SA · Admin


---

## Website


### Home page  `360:13982`  (1440×6978) — 171 texts

- The office your team walks into, and the attendance that proves it.
- Sara joined Studio A
- 6:07 PM · on time (grace 10 min)
- Cirvo is a virtual office where mentors and students move, talk and meet in one shared space — while every arrival, late minute and connected hour is measured and reported.
- Recording uploaded
- Create your office · Walk around the demo · Saved to Google Drive · 48 min
- Nadeem Academy · Orbit Labs · Masar Bootcamp · Qimma Tech · Lumen School
- From schedule to report, without anyone filling a sheet
- Attendance is calculated from what actually happens in the office, not from what was planned.
- 1 · 2 · 3 · 4
- Schedule · Join · Measure · Report
- Set days, hours, timezone and a grace period for each mentor and student. · Members sign in with their phone and walk into the virtual office. · Joins, heartbeats, disconnects and breaks become verified connected time. · Daily, weekly and monthly reports per team, mentor and student, exportable to CSV.
- Lateness you can explain to anyone
- Scheduled start · Grace (min) · First join
- Counted lateness is the time after scheduled start, minus the grace period your organization sets. · 6:00 PM · 10 · 6:15 PM
- Six clear statuses: On time, Late, Absent, Partial, Excused, Pending review · 5
- Late
- Raw lateness 15 min − grace 10 min
- Reconnects never double-count time across tabs or devices · counted minutes
- Every correction needs a reason and lands in the audit log
- Recordings land in your Google Drive by themselves
- Frontend standup · Dec 1
- Uploded
- 48 min · 612 MB
- Connect Drive once, pick a folder, and finished meetings upload in the background with retries.
- Design critique · Dec 1
- Uploding
- 1h 12m · 1.1 GB
- Organized as Organization / Year / Month / Team / Session
- Backend office hours
- Attempt 2 of 5 · Retrying · Links stay private by default
- Failed uploads alert an admin with a safe retry
- Private workspace link
- Links that open the right door, and only that door · Active
- Still needs sign-in and membership
- Public guest link
- Expires Dec 8 · max 20 guests · host approval · Active
- Private links still require sign-in. Guest links come with expiry, a participant cap and host approval. A guest can never act as a student or mentor.
- Member invitation
- Active
- For a pending, approved member
- See access link
- Passwordless link
- Active
- Single use · bound to one person · 15 min
- Everyone sees what their role allows
- Permissions are checked on the server for every request — hiding a button is never the security.
- Super admin · Organization admin · Mentor · Student · Guest
- Runs the platform, plans and health. Customer content access is audited. · Members, schedules, reports, Drive and links — for their own organization only. · Own schedule, sessions and attendance. Records meetings when allowed. · Joins permitted spaces, sees own schedule and attendance. · Limited room, time and features through a guest link.
- Priced per seat, billed simply
- Every plan includes the virtual office, attendance and audit log.
- Most teams
- Starter · Academy · Institution
- For a single cohort getting started. · For mentors and students across several teams. · For schools and companies with compliance needs.
- $0 · $8 · $14
- / seat / month
- / seat / month
- ✓ · Up to 15 members · ✓ · Unlimited members · ✓ · Everything in Academy
- ✓ · 1 workspace, 4 rooms · ✓ · 5 workspaces, unlimited rooms · ✓ · Custom retention policies
- ✓ · Daily attendance report · ✓ · Weekly & monthly reports · ✓ · Advanced analytics
- ✓ · CSV export · ✓ · Google Drive recordings · ✓ · Dedicated support
- ✓ · Guest & passwordless links
- Start free · Start 14-day terial · Talks to sales
- Questions teams ask before switching
- Does a schedule mark someone present? · −
- No. Presence only comes from a verified join. A schedule alone never creates a present event.
- Is connected time the same as working time? · +
- ⟦hidden: No, and we label it honestly. Connected time, idle time and audio/video participation are reported separately.⟧
- How do people sign in? · +
- ⟦hidden: With the phone number registered to their organization and a password. Password reset uses a one-time SMS code.⟧
- Can Organization A see Organization B? · +
- ⟦hidden: Never. Every organization’s data is isolated, even if someone guesses a record ID.⟧
- What teams that moved to Cirvo say
- From small bootcamps to academies with hundreds of students.
- “
- We stopped chasing attendance sheets. The report is ready before the session ends. · Students like walking into the office more than any meeting. We feel like one team again. · The grace period and audit log settle any attendance dispute in a minute.
- Mona Adel · Omar Haddad · Laila Mansour
- MA · OH · LM
- Program lead, Masar Bootcamp · Frontend mentor, Masar Bootcamp · Academy director, Qimma Tech
- Learn more about Cirvo
- All feature · Security & Privacy · Help center
- Virtual office, attendance, schedules, reports and recordings. · Organization isolation, server-side permissions and an immutable audit log. · Step-by-step guides for admins, mentors and students.
- See feature · How we protect your data · Open the help center
- Open your office before tomorrow’s first session
- 14 days free. No card. Bring your team in with a link.
- Start free · Compare plance

### Feature  `360:14380`  (1440×3916) — 98 texts

- ⟦hidden: The office your team walks into, and the attendance that proves it.⟧
- Feature
- Everything your team needs to work together, in one place
- A virtual office you move around in, attendance that counts itself, and recordings saved to Drive without anyone remembering.
- Six parts that work together
- Each part feeds the next, so attendance and reports come from what really happened.
- ⟦hidden: Smart attendance⟧
- Smart attendance
- Every event becomes one clear status.
- Joined · 6:07 PM
- Virtual office
- Heartbeat confirmed
- 7:00 PM
- Rooms, desks and a lounge. Walk up to someone and audio and video start on their own; private rooms stay locked.
- Disconnected · 7:20 PM
- Reconnected, not double counted · 7:22 PM /
- Lobby · Public · Mentor Room A · Private
- SA · OM · On Time
- LK
- Yusuf, mentor · Nour, student
- ⟦hidden: Smart attendance⟧
- Reports
- Lounge · Proximity audio · Focus room · Quiet
- TZ · MB · Daily, weekly and monthly, exportable to CSV. /
- HM · RJ · AD
- 93%
- ▲ 15%
- Punctuality, last 8 weeks
- OH · LM · SN · HF · FA · 14 online now, 2 talking in the Lobby · Walk around the demo
- Schedules · ⟦hidden: Smart attendance⟧ · Recordings to Drive · ⟦hidden: Smart attendance⟧ · Access links · ⟦hidden: Smart attendance⟧
- Days, hours, time zone and grace period. / · Uploads to your folder, with retries. / · The right door, and only that door.
- Private
- Frontend standup · sign-in required
- Uploaded
- Guest · expires Dec 8
- Design critique · Uploading
- Passwordless · single use
- S · M · T · W · T · F
- The details that make a difference
- Small things that make the numbers in your reports worth trusting.
- The usual attendance sheet · With Cirvo
- Two tabs or a dropped connection get counted twice. · Counted once across tabs and devices, with disconnected time kept separate.
- Reconnects
- Marked absent at 6:01 PM, before anyone had a chance to join.
- Verification window · Absent only after the session and its verification window end.
- Cells edited quietly, with no record of who or why. · Every change needs a reason and lands in the audit log with the actor and time.
- Corrections
- Connected time, idle time and audio/video participation, each shown honestly on its own.
- What gets measured · One number labelled “hours worked”.

### About Cirvo  `360:14783`  (1440×2850) — 49 texts

- About Cirvo
- Built so remote teams feel like they share one place
- We started when we saw bootcamps and academies losing hours every week on attendance sheets nobody trusted.
- 120+ · 9,000+ · 4.2M · 99.9%
- organizations use Cirvo · students and mentors · connected hours measured · uptime
- Our story
- In 2024 we ran an online bootcamp for 200 students. Every day we spent an hour matching meeting links against the attendance sheet, and the numbers still disagreed.
- So we built Cirvo: a virtual office people like walking into, with attendance that comes out of it by clear rules anyone can explain.
- What we believe
- Honest numbers
- Honest numbers
- Numbers you can explain
- We call connected time connected time, not productivity.
- Privacy first
- Your data stays yours · Connected
- In the product
- Idle
- In every report, connected, idle and audio/video time sit in separate columns, each with its rule.
- Audio / video
- Real simplicity
- One button to start
- The team
- YF · MR · HS · KN
- Available، Studio A
- Focusing، Focus room · Available، Lounge · In a call، Lobby
- Yasmin Fouad
- Mohamed Rashad · Heba Samy · Khaled Nabil
- Co-founder, CEO
- Co-founder, CTO · Head of design · Customer success
- Ran a 200-student bootcamp before building Cirvo.
- Owns the attendance engine and its rules. · Draws every room in the virtual office.
- Onboards every new academy personally.

### Secuirty  `360:14961`  (1440×1986) — 25 texts

- Security & privacy
- Your data stays yours
- Built from day one on organization isolation, server-side permissions and an audit log nobody can edit.
- Full organization isolation · Server-side permissions · Immutable audit log
- Every request checks the organization on the server. Guessing a record ID shows nothing. · Hiding a button is not security. Every action is checked by role. · Changes to attendance, roles and links are logged with who, when and why.
- Recordings in your Drive · Phone sign-in · Retention policies
- Files go to your organization’s folder, private links by default. · 12+ character passwords and one-time SMS reset codes that expire in 5 minutes. · Choose how long data stays; it is deleted automatically and logged.
- How we protect data
- Encryption in transit (TLS 1.2+) and at rest · One sign-in error for a wrong number or wrong password
- Passwords stored with a strong hash, never as text · Attempt limits per number and per device
- Sessions revoked on every device when a password changes
- Any staff access to customer data is logged
- Found a vulnerability?
- Report an issue
- Send it to security@cirvo.app and we will respond within 48 hours.

### Contact  `360:15057`  (1440×1443) — 25 texts

- Contact
- Want to try Cirvo with your team? Talk to us
- We reply within one business day. Need a live demo? We will book a time with you.
- Email
- Send us a message
- hello@cirvo.app
- Name · Organization
- Phone & WhatsApp
- +20 10 0000 1234
- ⟦hidden: Hint⟧
- Phone number · Email
- +20 · Reply hours
- Sun – Thu, 9 AM – 6 PM
- ⟦hidden: Hint⟧
- Team size
- 1-15 · Office
- Cairo, Egypt
- Your message
- ⟦hidden: Hint⟧
- Send message

### Help  `360:15123`  (1440×2192) — 31 texts

- Security & privacy
- How can we help?
- Search the guides or pick a topic below.
- How do i change the grace period?
- Getting started · Virtual office · Attendance & lateness
- Create your organization and invite your team · Rooms, audio, video and screen sharing · Statuses, grace period and corrections
- 8 articles · 12 articles · 10 articles
- Reports · Recordings & Drive · Account & billing
- Reading reports and exporting · Connecting and fixing uploads · Plans, payment and seats
- 6 articles · 7 articles · 9 articles
- Most read
- How is counted lateness calculated?
- Why does a student show “Pending review”?
- Connecting Google Drive and picking a folder
- Creating a guest link for an outside speaker
- A student forget their password
- Still need help?
- Contact support
- Support replies during business hours.

### Pricing  `360:15196`  (1440×2734) — 113 texts

- Priced per seat, billed simply
- Every plan includes the virtual office, attendance and audit log.
- Monthly · Yearly · 2 months free
- Most teams
- Starter · Academy · Institution
- For mentors and students across several teams.
- For a single cohort getting started. · For schools and companies with compliance needs.
- $0 · $8 · $14
- / seat / month
- ✓ · Up to 15 members · ✓ · Unlimited members · ✓ · Everything in Academy
- ✓ · 1 workspace, 4 rooms · ✓ · 5 workspaces, unlimited rooms · ✓ · Custom retention policies
- ✓ · Daily attendance report · ✓ · Weekly & monthly reports · ✓ · Advanced analytics
- ✓ · CSV export · ✓ · Google Drive recordings · ✓ · Dedicated support
- ✓ · Guest & passwordless links
- Start free · Start 14-day terial · Talks to sales
- Compare plans in detail
- Compare limits and included features. Prices shown are for monthly billing.
- Most teams
- Plan features · Starter · Institution
- Academy
- Monthly billing · $0 / seat / month · $8 / seat / month · $14 / seat / month
- Workspace & members
- Members · Up to 15 · Unlimited
- Workspaces · 1 · 5
- Rooms · 4 · Unlimited
- Virtual office · Included
- Attendance tracking · Included
- Audit log · Included
- Reporting & recordings
- Attendance reports · Daily · Weekly & monthly
- CSV export · Included · Not listed
- Google Drive recordings · Not listed · Included
- Access, governance & support
- Guest & passwordless links · Not listed · Included
- Custom retention policies · Not listed · Included
- Advanced analytics · Not listed · Included
- Dedicated support · Not listed · Included
- Institution includes everything in Academy. “Not listed” means the current plan description does not specify that feature.

---

## Authentication


### authantication 1  `360:16470`  (1440×894) — 16 texts

- cirvo
- Sign in
- Students and companies sign in with their phone number and password.
- Phone number
- +20 · XXX XXX XXXX
- Password
- password
- ⟦hidden: Hint⟧
- Forgot password?
- sign in
- or
- Register your company
- We stopped chasing attendance sheets. The report is ready before the session ends. · Students don’t register. Sign in with the account your company created for you.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 4  `360:16594`  (1440×900) — 17 texts

- cirvo
- Sign in
- Students and companies sign in with their phone number and password.
- Phone number
- +20 · 5X XXX XXXX
- Password
- password
- ⟦hidden: Hint⟧
- Forgot password?
- Bright Academy is still waiting for admin approval. You can sign in as soon as it’s approved.
- sign in
- or
- Register your company
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Students don’t register. Sign in with the account your company created for you.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 5  `360:16719`  (1440×900) — 17 texts

- cirvo
- Sign in
- Students and companies sign in with their phone number and password.
- Phone number
- +20 · 5X XXX XXXX
- Password
- password
- ⟦hidden: Hint⟧
- Forgot password?
- Bright Academy’s registration wasn’t approved: We couldn’t verify the company. Contact support if you think this is a mistake.
- sign in
- or
- Register your company
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Students don’t register. Sign in with the account your company created for you.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 2  `360:16844`  (1440×996) — 26 texts

- cirvo
- ← Back to sign in
- Register your company
- Send a request. Once an admin approves it, you can sign in and create accounts for your students.
- Company name
- Test Academy
- ⟦hidden: Hint⟧
- Your full name
- Ali Hassan
- ⟦hidden: Hint⟧
- Phone number
- +20 · 111 222 3334
- Password
- •••••••••
- ⟦hidden: Hint⟧
- Confirm Password
- •••••••••
- ⟦hidden: Hint⟧
- Number of students
- 21–50
- We stopped chasing attendance sheets. The report is ready before the session ends. · ⟦hidden: Hint⟧
- I agree to the Terms and Privacy policy
- Mona Adel, Program lead at Masar Bootcamp · Send request

### authantication 6  `360:16975`  (1440×900) — 10 texts

- cirvo
- ← Back to sign in
- Reset your password
- Enter the phone number on your account. We’ll text you a 4-digit code.
- Phone number
- +20 · 111 222 3334
- Send code
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 7  `360:17091`  (1440×900) — 14 texts

- cirvo
- ← Change number
- Reset your password
- Enter the phone number on your account. We’ll text you a 4-digit code.
- ⟦hidden: 1⟧
- 1 · 2
- New password
- At least 8 characters
- ⟦hidden: Hint⟧
- Verify
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 8  `360:17212`  (1440×892) — 14 texts

- cirvo
- Reset your password
- Enter the phone number on your account. We’ll text you a 4-digit code.
- 1 · 2 · 3 · 4
- New password
- ••••••••••
- ⟦hidden: Hint⟧
- Verifying…
- Didn’t get it? Resend in 24s
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Mona Adel, Program lead at Masar Bootcamp

### authantication 9  `360:17333`  (1440×900) — 6 texts

- cirvo
- Password reset
- You can now sign in with your new password.
- back to sign in
- We stopped chasing attendance sheets. The report is ready before the session ends.
- Mona Adel, Program lead at Masar Bootcamp

---

## Admin dashboard


### Admin (overview)  `360:17693`  (1440×1865) — 91 texts

- Good evening, Mona
- All teams · Frontend · Backend · UI/UX
- Tuesday, December 1, 2026 · 14 members expected today
- Present now · On time
- 11 · 6
- of 14 expected · ▲ 6%
- Late · Absent · Pending review
- 4 · 1
- ▲ 1 · final after window · needs a decision
- Attendance by date · Today · Yesterday · Pick a date
- Tuesday, December 1, 2026
- Late · Mobile · Absent · Mobile
- KS · Karim Saeed · +1 202 555 0104 · SR · Salma Reda · +1 202 555 0105
- Sample phone numbers shown.
- Punctuality, last 14 days · On time · Late · Absent · Needs your review
- Open All
- Pending review
- LM · Laila Mansour
- Reconnected 4 times · 2h 30m confirmed
- Partial
- DF · Dina Fouad
- Left 1h 40m early
- Late
- KS · Karim Saeed
- Joined 15 min late, asked for correction
- Absent
- SR · Salma Reda
- No join yet · window ends 10:30 PM
- Live in the office now · Enter office · Teams compared
- this week
- OH · Omar Haddad · Frontend · 94% · punctual
- Studio A · In a conversation
- Sara Nabil · Backend · 87% · punctual
- SN
- Mentor desks · Available
- UI/UX · 91% · punctual
- Youssef Kamal
- YK
- Lounge · Available
- Connected time shows time connected to the office, not productive work.
- Nour Hassan
- NH
- Lobby · In a conversation
- Hany Fathy
- HF
- Studio A · Available
- Farida Aly
- FA
- Mentor desks · Available

### Virtual office  `360:17967`  (1440×1219) — 37 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Online · 14
- You are in
- Omar Haddad
- OH · Lobby
- Studio A
- Laila Mansour
- LM · Studio A
- Karim Saeed
- KS · Studio A
- Nour Hassan
- NH
- Studio A
- Ahmed Samir
- AS
- Lounge
- Farida Aly
- FA
- Lounge
- Hany Fathy
- HF · Mentor desks
- Dina Fouad
- DF · Focus room
- MA · TG
- You · Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave

### Student   `360:18155`  (1440×1219) — 123 texts

- Students
- Invite students · CSV export
- Finished recordings upload to Google Drive automatically.
- Total students · Avg. attendance · Below minimum · Late arrivals this week
- 32 · 88% · 4 · 11
- ▲ 4 this month · Minimum 80% · Need follow-up · ▼ 3 vs last week
- Sara Nabil
- All · Frontend · Backend · UI/UX · Search students
- SN · Student, Frontend cohort
- On track
- Student · Cohort · Mentor · Attendance · Late · Status
- Mentor · Omar Haddad
- Sara Nabil · Frontend · Omar Haddad · 92% · 1 · On track · +20 10 1731 2397
- SN · +20 10 1731 2397 · Mobile
- Joined · Sep 12, 2026
- Youssef Kamal · Last seen · Today, 5:58 PM
- YK · Backend · Hany Fathy · 84% · 3 · On track
- +20 10 2462 2794
- 92% · 71h · 1
- Karim Saeed · Backend · Hany Fathy · 78% · 5 · Attendance · Connected · Late
- KS · +20 10 3924 3588 · Below min.
- Last 4 weeks
- Nour Hassan
- NH · UI/UX · Layla Mansour · 81% · 4 · Watching
- +20 10 4655 3985
- Mariam Tarek · Frontend · Omar Haddad · 93% · 1
- MT · +20 10 6117 4779 · Under review
- On time · Late · Absent
- Ahmed Samir
- AS · Backend · Hany Fathy · 86% · 2 · On track · Open student report
- +20 10 6848 5176
- Send message
- Farida Ali · UI/UX · Layla Mansour · 79% · 3
- FA · +20 10 7579 5573 · Below min.
- Ziad Morsy
- ZM · Frontend · Omar Haddad · 74% · 6 · Below min.
- +20 10 8310 5970
- Salma Reda · Frontend · Omar Haddad · 88% · 2
- SR · +20 10 41 6367 · On track

### Access Link  `360:18430`  (1440×1219) — 49 texts

- Access links
- Create link
- Every link is scoped, can expire and can be revoked.
- Active links · Guests this month · Revoked links
- 3 · 27 · 4
- Link · Type · Destination · Expires · Usage · Status
- cirvo.app/w/masar-hq · Private space · Masar HQ · Never expires · — · Active · Revoke
- Revoke
- cirvo.app/g/open-day · Public guest · Guest booth · Dec 8 · 7 / 20 · Active
- cirvo.app/i/8f2k… · Member invite · Backend team · Dec 5 · 0 / 1 · Active · Revoke
- cirvo.app/p/x91… · Passwordless · Studio A · 15 minutes · 1 / 1 · Used
- cirvo.app/g/nov-demo · Public guest · Reception · Nov 28 · 20 / 20 · Expired
- A private link still requires sign-in and membership. A guest link has an expiry, a participant cap and host approval. A passwordless link works once, for one person.

### Audit log  `360:18546`  (1440×1219) — 24 texts

- Audit log
- Append-only. Shows who changed what, when, and why.
- Mona Adel edited Youssef Kamal’s attendance
- 6:42 PM
- Reason: internet outage, ticket #4471
- Late · Excused
- Hany Fathy started a recording in Studio A
- 5:10 PM
- Mona Adel changed the Frontend schedule
- 3:03 PM
- 18:00–22:00 · 17:30–21:30
- Mona Adel reconnected Google Drive
- 12:20 PM
- Layla Mansour was promoted to mentor
- 9:01 AM
- Student · Mentor
- Guest link cirvo.app/g/nov-demo expired
- Yesterday
- Mona Adel revoked Ziad Morsy’s sessions on all devices
- Yesterday
- Reason: phone changed

### Plan & Billing  `360:18623`  (1440×1219) — 41 texts

- Plan & billing
- You’re on the Academy trial.
- Usage this month · Current plan
- Seats · 46 / 60
- Academy, trial
- Spaces · 2 / 5 · 9 days left. Then $8 per seat per month.
- Add payment method · Compare plans
- Recording storage · 38 GB / 100 GB
- Guest minutes · 1240 / 5000
- Invoices
- Month · Plan · Amount · Status
- Nov 2026 · Starter → Academy · $0.00 · Trial · PDF
- PDF
- Oct 2026 · Starter → Academy · $120.00 · Paid
- Sep 2026 · Starter → Academy · $120.00 · Paid · PDF
- Aug 2026 · Starter → Academy · $96.00 · Paid · PDF

### Setting  `360:18723`  (1440×1219) — 30 texts

- Preferences
- Save change
- Organization rules that shape attendance and access.
- Attendance policy · Appearance & security
- Time zone · Grace period (min)
- Dark mode
- Africa/Cairo (UTC+2) · 10
- Arabic interface
- Heartbeat every (sec) · Minimum attendance
- 30 · 80%
- Recording consent notice
- Shown to everyone when a recording starts
- Track idle time separately
- Shown as idle, not absent · Daily email summary
- 8:00 AM to 3 recipients
- Allow breaks
- Members can start and end a break · Two-step verification
- Soon
- Lateness alerts for mentors
- Danger zone
- Delete attendance data older than one year
- Delete data
- This can’t be undone, and it’s recorded in the audit log.

### Virtual office  `360:18805`  (1440×1219) — 52 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Online · 14
- You are in
- Omar Haddad · Lobby
- OH · Create access link
- Studio A
- Laila Mansour
- LM · Guests never get a student or mentor identity.
- Studio A
- KS · Karim Saeed
- Studio A · Type · Room
- Nour Hassan
- NH · Studio A
- Expires · Participant cap
- Ahmed Samir
- AS · Lounge
- 06/16/26 · 20
- Farida Aly
- FA
- Lounge · Host approval
- Hany Fathy
- HF
- Mentor desks
- Dina Fouad
- DF · Focus room · Microphone
- Camera
- Screen share
- MA · TG
- Chat · You · Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave · Cancel · Create link

### Message  `360:19042`  (1440×1219) — 27 texts

- Messages
- Channels and direct messages
- Channels · # general
- general#
- 18:01 · Omar Haddad
- OH
- Frontend#
- Good evening everyone, Studio A is open for the standup.
- Mentors#
- 18:03 · Sara Nabil18:03
- Direct messages · SN
- Laila Mansour · On my way, walking over now 🚶‍♀️
- LM
- SN · Sara Nabil
- HF · 18:10 · Laila Mansour
- Backend office hours moved to the Lounge today.
- Okay, I’ll come to you after the session
- Write a message · Send

### Today’s attendance  `360:19105`  (1440×1343) — 159 texts

- Today’s attendance
- Export CV
- Statuses are final only after each session and its verification window end.
- On time · Late · Absent · Partial · Excused · Pending review
- 6 · 4 · 1
- 21/01/2026 · All teams · All roles · All status
- Counted / lateness
- Member · Team · Scheduled · First join · Connected · Disconnects · Status
- Omar Haddad
- OH · Frontend · 9:00 AM – 1:00 PM · 9:58 AM · 0 · 3h 40m · 0 · On time · Adjust
- Mentor
- SN · Sara Nabil · Frontend · 9:00 AM – 1:00 PM · 10:12 AM · 2 · 3h 11m · 3 · Late · Adjust
- Student
- Youssef Kamal · Backend · 3h 26m · Adjust
- YK · Student · 10:00 AM – 2:00 PM · 10:25 AM · 0 · 2 · On time
- Laila Mansour · 2h 30m · Adjust
- LM · UI/UX · 10:00 AM – 2:00 PM · 12:55 PM · 0 · 4 · Pending review
- Mentor
- Karim Saeed
- KS · Backend · 10:00 AM – 2:00 PM · 1:15 PM · 15 · 2h 37m · 0 · Late · Adjust
- Student
- Nour Hassan · UI/UX · 1:00 PM – 5:00 PM · — · 0 · 3h 5m · 3 · On time · Adjust
- NH · Student
- Hany Fathy · 2h 33m · Adjust
- HF · Backend · 1:00 PM – 5:00 PM · 2:06 PM · 5 · 2 · Late
- Mentor
- Mariam Tarek
- MT · Frontend · 2:00 PM – 6:00 PM · 6:07 PM · 0 · — · 0 · Excused · Adjust
- Student
- AS · Ahmed Samir · Backend · 2:00 PM – 6:00 PM · 6:15 PM · 0 · 2h 44m · 0 · On time · Adjust
- Student
- Farida Aly · UI/UX · 3h 37m · Adjust
- FA · Student · 6:00 PM – 10:00 PM · — · 0 · 3 · On time
- Ziad Morsi · 3h 5m · Adjust
- ZM · Frontend · 6:00 PM – 10:00 PM · 5:55 PM · 5 · 2 · Late
- Student
- Dina Fouad
- DF · UI/UX · 6:00 PM – 10:00 PM · 7:10 PM · 60 · 1h 35m · 0 · Absent · Adjust
- Student

### Desktop - 18  `360:19469`  (1440×1343) — 164 texts

- Today’s attendance
- Export CV
- Statuses are final only after each session and its verification window end.
- On time · Late · Absent · Partial · Excused · Pending review
- 6 · 4 · 1
- 21/01/2026 · All teams · All roles · All status
- CSV ready
- Copy it into a spreadsheet. Respects your role and timezone. · Counted / lateness
- Member · Team · Scheduled · First join · Connected · Disconnects · Status
- Omar Haddad · member,team,scheduled_start,first_join,counted_lateness_min,connected_min,disconnects,status / Omar Haddad,Frontend,9:00 AM,8:55 AM,0,220,0,ontime / Sara Nabil,Frontend,9:00 AM,9:12 AM,2,191,3,late / Youssef Kamal,Backend,10:00 AM,9:58 AM,0,206,2,ontime / Laila Mansour,UI/UX,10:00 AM,10:12 AM,0,150,4,pending / Karim Saeed,Backend,10:00 AM,10:25 AM,15,157,0,late / Nour Hassan,UI/UX,1:00 PM,12:55 PM,0,185,3,ontime / Hany Fathy,Backend,1:00 PM,1:15 PM,5,153,2,late / Mariam Tarek,Frontend,2:00 PM,,0,0,0,excused / Ahmed Samir,Backend,2:00 PM,2:06 PM,0,164,0,ontime / Farida Aly,UI/UX,6:00 PM,6:07 PM,0,217,3,ontime / Ziad Morsi,Frontend,6:00 PM,6:15 PM,5,185,2,late / Salma Reda,Frontend,6:00 PM,,0,0,0,absent / Tamer Gad,Backend,6:00 PM,5:55 PM,0,196,0,ontime / Dina Fouad,UI/UX,6:00 PM,7:10 PM,60,95,3,partia · 3h 40m · Adjust
- OH · Frontend · 9:00 AM – 1:00 PM · 9:58 AM · 0 · On time
- Mentor
- Sara Nabil
- SN · Frontend · 9:00 AM – 1:00 PM · 10:12 AM · 2 · 3h 11m · 3 · Late · Adjust
- Student
- Youssef Kamal · Backend · 10:00 AM – 2:00 PM · 10:25 AM · 0 · 3h 26m · 2 · On time · Adjust
- YK · Student
- Laila Mansour · 2h 30m · Adjust
- LM · Mentor · UI/UX · 10:00 AM – 2:00 PM · 12:55 PM · 0 · 4 · Pending review
- Karim Saeed · 2h 37m
- KS · Backend · 10:00 AM – 2:00 PM · 1:15 PM · 15 · 0 · Late · Adjust
- Student
- NH · Nour Hassan · UI/UX · 1:00 PM – 5:00 PM · — · 0 · 3h 5m · 3 · On time · Adjust
- Student
- Hany Fathy · Backend · 2h 33m · Adjust
- HF · Mentor · 1:00 PM – 5:00 PM · 2:06 PM · Close · 5 · Copy CV · 2 · Late
- Mariam Tarek · — · Adjust
- MT · Frontend · 2:00 PM – 6:00 PM · 6:07 PM · 0 · Excused
- Student
- Ahmed Samir
- AS · Backend · 2:00 PM – 6:00 PM · 6:15 PM · 0 · 2h 44m · 0 · On time · Adjust
- Student
- Farida Aly · UI/UX · 6:00 PM – 10:00 PM · — · 0 · 3h 37m · 3 · On time · Adjust
- FA · Student
- Ziad Morsi · 3h 5m · Adjust
- ZM · Student · Frontend · 6:00 PM – 10:00 PM · 5:55 PM · 5 · 2 · Late
- Dina Fouad · 1h 35m
- DF · UI/UX · 6:00 PM – 10:00 PM · 7:10 PM · 60 · 0 · Absent · Adjust
- Student

### Schedules  `360:19852`  (1440×1206) — 63 texts

- Schedules
- Recurring weekly sessions in Africa/Cairo. Changes apply forward; past reports keep their original policy.
- Everyone · Mentors · Students · New schedule
- Sat 28 · Sun 29 · Mon 30 · Tue 1 · Wed 2 · Thu 3 · Fri 4
- 9 AM · Frontend cohort
- 9:00 AM – 1:00 PM
- 10 AM · 10 min grace
- Backend cohort
- 10:00 AM – 2:00 PM
- 10 min grace
- 11 AM · Layla, review
- 11:00 AM – 1:00 PM
- 12 PM · 10 min grace
- 1 PM · UI/UX studio
- 1:00 PM – 5:00 PM
- 2 PM · Omar, office hours · 10 min grace
- 2:00 PM – 4:00 PM
- 10 min grace
- 3 PM · Hany, office hours · Public holiday
- 3:00 PM – 5:00 PM
- 10 min grace
- 4 PM · Extra session
- 4:00 PM – 5:30 PM
- 5 PM · 10 min grace
- 6 PM · Evening track
- 6:00 PM – 10:00 PM
- 7 PM · 10 min grace
- 8 PM
- 9 PM

### Schedules  `360:19965`  (1440×1206) — 82 texts

- Schedules
- Recurring weekly sessions in Africa/Cairo. Changes apply forward; past reports keep their original policy.
- Everyone · Mentors · Students · New schedule
- Sat 28 · Sun 29 · Mon 30 · Tue 1 · Wed 2 · Thu 3 · Fri 4
- 9 AM
- Frontend cohort
- 9:00 AM – 1:00 PM
- 10 min grace
- 10 AM · Backend cohort
- New schedule · 10:00 AM – 2:00 PM
- 11 AM · 10 min grace · Layla, review
- Repeats every week until you change it.
- 11:00 AM – 1:00 PM
- 10 min grace
- 12 PM
- Members or team
- 1 PM · UI/UX studio
- Start · 1:00 PM – 5:00 PM · End · 1:00 PM – 5:00 PM
- 2 PM · 10 min grace
- Omar, office hours
- 2:00 PM – 4:00 PM · 06:00  PM · 10:00  PM
- 10 min grace
- 3 PM · Hany, office hours
- 3:00 PM – 5:00 PM · Public holiday
- Grace period (min)
- 4 PM · 10 min grace
- Extra session
- 10 · Timezone · 4:00 PM – 5:30 PM
- 10 min grace
- 5 PM
- Sat · Sun · Mon · Tue · Wed · Thu · Fri
- 6 PM · Evening track
- Cancel · 6:00 PM – 10:00 PM · Create Schedule · 6:00 PM – 10:00 PM
- 10 min grace
- 7 PM
- 8 PM
- 9 PM

### Reports  `360:20108`  (1440×1462) — 107 texts

- Reports
- Scheduled vs attended, punctuality and connected time.
- Daily · Weekly · Monthly · Email schedule
- Scheduled hours vs verified connected hours · Punctuality trend · %
- By member
- Member · Role · Sessions · Punctuality · Avg. lateness · Connected / scheduled · Left early
- Omar Haddad
- OH · Mentor · 20 / 20 · 98% · 0 min · 76h / 80h · 0
- Frontend
- Sara Nabil
- SN · Student · 19 / 20 · 91% · 3 min · 74h / 80h · 1
- Frontend
- Youssef Kamal · 84%
- YK · Backend · Student · 18 / 20 · 6 min · 72h / 80h · 2
- Layla Mansour
- LM · Mentor · 17 / 20 · 77% · 0 min · 70h / 80h · 0
- UI/UX
- Karim Saeed · Student · 20 / 20 · 92% · 3 min · 68h / 80h · 1
- KS · Backend
- Nour Hassan
- NH · Student · 19 / 20 · 85% · 6 min · 66h / 80h · 2
- UI/UX
- Hany Fathy · Mentor · 18 / 20 · 78% · 0 min · 64h / 80h · 0
- HF · Backend
- Mariam Tarek
- MT · Student · 17 / 20 · 93% · 3 min · 76h / 80h · 1
- Frontend
- Ahmed Samir
- AS · Student · 20 / 20 · 86% · 6 min · 74h / 80h · 2
- Backend
- Farida Ali · 79%
- FA · UI/UX · Student · 19 / 20 · 0 min · 72h / 80h · 0

### Reports  `360:20404`  (1440×1462) — 115 texts

- Reports
- Scheduled vs attended, punctuality and connected time.
- Daily · Weekly · Monthly · Email schedule
- Scheduled hours vs verified connected hours · Punctuality trend · %
- Email schedule
- By member
- Send this report automatically.
- Member · Role · Sessions · Punctuality · Avg. lateness · Connected / scheduled · Left early
- OH · Omar Haddad · Frequency · Mentor · 20 / 20 · 98% · 0 min · 76h / 80h · 0
- Frontend
- Recipients
- Sara Nabil
- SN · Frontend · Student · 19 / 20 · 91% · 3 min · 74h / 80h · 1
- mona@masar.academy, ops@masar.academy
- Youssef Kamal
- YK · ⟦hidden: Hint⟧ · Student · 18 / 20 · 84% · 6 min · 72h / 80h · 2
- Backend
- Close · Schedule report
- Layla Mansour · Mentor · 17 / 20 · 77% · 0 min · 70h / 80h · 0
- LM · UI/UX
- Karim Saeed
- KS · Student · 20 / 20 · 92% · 3 min · 68h / 80h · 1
- Backend
- Nour Hassan · Student · 19 / 20 · 85% · 6 min · 66h / 80h · 2
- NH · UI/UX
- Hany Fathy
- HF · Mentor · 18 / 20 · 78% · 0 min · 64h / 80h · 0
- Backend
- MT · Mariam Tarek · Student · 17 / 20 · 93% · 3 min · 76h / 80h · 1
- Frontend
- Ahmed Samir
- AS · Backend · Student · 20 / 20 · 86% · 6 min · 74h / 80h · 2
- Farida Ali
- FA · Student · 19 / 20 · 79% · 0 min · 72h / 80h · 0
- UI/UX

### Members  `360:20712`  (1440×1462) — 122 texts

- Members
- Invite member
- 46 members across 3 teams
- All · Mentors · Students · Pending invites · All teams
- Member · Mobile · Role · The team · Presence · Membership
- OH · Omar Haddad · +20 10 1000 2000 · Mentor · Frontend · Online · Active · Revoke sessions
- Frontend
- Sara Nabil
- SN · +20 10 1731 2397 · Student · Frontend · Online · Active · Revoke sessions
- Frontend
- Youssef Kamal · +20 10 2462 2794 · Student · Backend · Away · Revoke sessions
- YK · Backend · Active
- Layla Mansour
- LM · +20 10 3193 3191 · Mentor · UI/UX · Offline · Active · Revoke sessions
- UI/UX
- Karim Saeed
- KS · +20 10 3924 3588 · Student · Backend · Online · Active · Revoke sessions
- Backend
- Nour Hassan · +20 10 4655 3985 · Student · UI/UX · In a meeting · Active · Revoke sessions
- NH · UI/UX
- Hany Fathy
- HF · +20 10 5386 4382 · Mentor · Backend · Online · Active · Revoke sessions
- Backend
- Mariam Tarek
- MT · +20 10 6117 4779 · Student · Frontend · Offline · Active · Revoke sessions
- Frontend
- Ahmed Samir · +20 10 6848 5176 · Student · Backend · Online · Active · Revoke sessions
- AS · Backend
- Farida Ali
- FA · +20 10 7579 5573 · Student · UI/UX · Online · Active · Revoke sessions
- UI/UX
- Ziad Morsy · Revoke sessions
- ZM · Frontend · +20 10 8310 5970 · Student · Frontend · Away · Invite pending
- SR · Salma Reda · +20 10 41 6367 · Student · Frontend · Offline · Active · Revoke sessions
- Frontend

### Members  `360:21042`  (1440×1462) — 131 texts

- Members
- Invite member
- 46 members across 3 teams
- All · Mentors · Students · Pending invites · All teams
- Member · Mobile · Role · The team · Presence · Membership
- Omar Haddad
- OH · +20 10 1000 2000 · Mentor · Frontend · Online · Active · Revoke sessions
- Frontend
- Sara Nabil · +20 10 1731 2397 · Student · Frontend · Online · Active · Revoke sessions
- SN · Frontend
- Youssef Kamal
- YK · +20 10 2462 2794 · Student · Backend · Away · Active · Revoke sessions
- Backend
- Layla Mansour · Revoke sessions
- LM · UI/UX · +20 10 3193 3191 · Mentor · UI/UX · Offline · Active
- Invite members
- KS · Karim Saeed · +20 10 3924 3588 · Student · Backend · Online · Active · Revoke sessions
- Backend
- They’ll get an SMS invite to join Masar Bootcamp.
- Nour Hassan
- NH · Phone numbers, one per line · +20 10 4655 3985 · Student · UI/UX · In a meeting · Active · Revoke sessions
- UI/UX
- +20 10 5555 0101 / +20 11 5555 0202
- Hany Fathy · +20 10 5386 4382 · Mentor · Backend · Online · Revoke sessions
- HF · Backend · Active
- ⟦hidden: Hint⟧
- MT · Mariam Tarek · +20 10 6117 4779 · Student · Frontend · Offline · Active · Revoke sessions
- Frontend
- Ahmed Samir · Team · Role
- AS · +20 10 6848 5176 · Student · Backend · Online · Active · Revoke sessions
- Backend
- Close · Send invitation
- Farida Ali · +20 10 7579 5573 · Student · UI/UX · Online · Revoke sessions
- FA · UI/UX · Active
- Ziad Morsy
- ZM · +20 10 8310 5970 · Student · Frontend · Away · Invite pending · Revoke sessions
- Frontend
- Salma Reda
- SR · +20 10 41 6367 · Student · Frontend · Offline · Active · Revoke sessions
- Frontend

### Rooms  `360:21387`  (1440×1462) — 46 texts

- Rooms
- New room
- Masar HQ workspace · room access is enforced by the server
- Reception · Studio A · Focus room
- Public · 3 inside · YK · SN · OH · Public · 4 inside · HF · NH · KS · LM · Private, invite only · 1 inside · MT
- go to room · Access rules · go to room · Access rules · go to room · Access rules
- Lounge · Mentor desks · Guest booth
- Public · 2 inside · FA · AS · Members only · 3 inside · HF · LM · OH · Guests allowed · 0 inside
- go to room · Access rules
- go to room · Access rules · go to room · Access rules

### Recording  `360:21582`  (1440×1462) — 54 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Google Drive, connected · Change folder · Disconnect
- ops@masar.academy → Cirvo Recordings / Masar Bootcamp / 2026 / 12 · Connected
- Session · Host · Duration · Size · Upload
- Frontend stand-up
- Omar Haddad · 48 min · 612 MB · Uploaded · Open in Drive
- Dec 1
- Uploading
- Design critique · Layla Mansour · 1h 12m · 1.1 GB
- Dec 1
- 64%
- Retrying
- Backend office hours · Hany Fathy · 55 min · 720 MB
- Dec 1
- Attempt 2 of 5, next in 30s
- Failed
- Evening track Q&A · Omar Haddad · 1h 30m · 1.4 GB · Retry upload
- Dec 1 · Drive storage is full. Free up space, then retry.
- UI/UX studio
- Layla Mansour · 2h 5m · 2.0 GB · Uploaded · Open in Drive
- Dec 1
- Mentors meeting
- Dec 1 · Hany Fathy · 25 min · 310 MB · Queued

### Recording  `360:21735`  (1440×1462) — 58 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Google Drive, connected · Connected · Change folder · Disconnect
- ops@masar.academy → Cirvo Recordings / Masar Bootcamp / 2026 / 12
- Session · Host · Duration · Size · Upload
- Frontend stand-up · Open in Drive
- Dec 1 · Omar Haddad · 48 min · 612 MB · Uploaded
- Design critique · Uploading
- Layla Mansour · 1h 12m · 1.1 GB
- Dec 1 · 64%
- Backend office hours · Retrying
- Hany Fathy · 55 min · 720 MB
- Dec 1
- Attempt 2 of 5, next in 30s
- Disconnect Google Drive?
- Evening track Q&A · Failed
- Omar Haddad · 1h 30m · 1.4 GB · Retry upload
- Dec 1 · New recordings will wait as Pending until you reconnect. Files already in Drive stay there. · Drive storage is full. Free up space, then retry.
- UI/UX studio · Open in Drive
- Dec 1 · Layla Mansour · Keep Connected · 2h 5m · 2.0 GB · Disconnect · Uploaded
- Mentors meeting · Hany Fathy · 25 min · 310 MB
- Dec 1 · Queued

### Rooms  `360:21899`  (1440×1462) — 54 texts

- Rooms
- New room
- Masar HQ workspace · room access is enforced by the server
- Reception · Studio A · Focus room
- Public · 3 inside · Public · 4 inside · Private, invite only · 1 inside
- YK · SN · OH · HF · NH · KS · LM · MT
- go to room · Access rules · go to room · Access rules · go to room · Access rules
- New room
- Draw it on the map after creating.
- Room name
- Lounge · Mentor desks · Guest booth
- Studio B
- Public · 2 inside · FA · AS · Members only · 3 inside · HF · LM · OH · Guests allowed · 0 inside
- ⟦hidden: Hint⟧
- go to room · Access rules · go to room · Access rules · go to room · Access rules
- Privacy
- Cancel · Create room

### Rooms  `360:22107`  (1440×1462) — 56 texts

- Rooms
- New room
- Masar HQ workspace · room access is enforced by the server
- Reception · Studio A · Focus room
- Public · 3 inside · Public · 4 inside · Private, invite only · 1 inside
- YK · SN · OH · HF · NH · KS · LM · MT
- Lobby
- go to room · Access rules · go to room · Access rules · go to room · Access rules
- Who can enter and what they can use.
- Private room
- Allow guests
- Microphone
- Lounge · Mentor desks · Guest booth
- Public · 2 inside · FA · AS · Members only · 3 inside · HF · LM · OH · Guests allowed · 0 inside
- Camera
- go to room · Access rules · go to room · Access rules · go to room · Access rules
- Screen share
- Recording allowed
- Cancel · Save rules

---

## Mentor dashboard


### Virtual office  `360:28070`  (1440×1024) — 37 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Online · 14
- You are in
- Omar Haddad · Lobby
- OH
- Studio A
- Laila Mansour
- LM
- Studio A
- Karim Saeed
- KS
- Studio A
- Nour Hassan
- NH · Studio A
- Ahmed Samir
- AS · Lounge
- Farida Aly
- FA
- Lounge
- Hany Fathy
- HF
- Mentor desks
- DF · Dina Fouad
- Focus room
- MA · TG
- You · Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave

### Setting  `360:28258`  (1440×1205) — 30 texts

- Preferences
- Save change
- Organization rules that shape attendance and access.
- Attendance policy · Appearance & security
- Time zone · Grace period (min)
- Dark mode
- Africa/Cairo (UTC+2) · 10
- Arabic interface
- Heartbeat every (sec) · Minimum attendance
- 30 · 80%
- Recording consent notice
- Shown to everyone when a recording starts
- Track idle time separately
- Shown as idle, not absent · Daily email summary
- 8:00 AM to 3 recipients
- Allow breaks
- Members can start and end a break · Two-step verification
- Soon
- Lateness alerts for mentors
- Danger zone
- Delete attendance data older than one year
- Delete data
- This can’t be undone, and it’s recorded in the audit log.

### Virtual office  `360:28340`  (1440×1219) — 52 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Online · 14 · You are in
- Omar Haddad · Lobby
- OH · Studio A · Create access link
- Laila Mansour
- LM · Guests never get a student or mentor identity.
- Studio A
- Karim Saeed
- KS
- Studio A · Type · Room
- Nour Hassan
- NH
- Studio A
- Expires · Participant cap
- Ahmed Samir
- AS · Lounge · 20
- 06/16/26
- Farida Aly
- FA · Lounge
- Host approval
- Hany Fathy
- HF
- Mentor desks
- Dina Fouad
- DF · Microphone
- Focus room
- Camera
- Screen share
- MA · TG
- Chat · You
- Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave · Cancel · Create link

### Message  `360:28576`  (1440×1024) — 27 texts

- Messages
- Channels and direct messages
- Channels · # general
- general#
- OH · 18:01 · Omar Haddad
- Frontend#
- Good evening everyone, Studio A is open for the standup.
- Mentors#
- 18:03 · Sara Nabil18:03
- Direct messages · SN
- LM · Laila Mansour · On my way, walking over now 🚶‍♀️
- SN · Sara Nabil · 18:10 · Laila Mansour
- HF
- Backend office hours moved to the Lounge today.
- Okay, I’ll come to you after the session
- Write a message · Send

### My sessions  `360:28639`  (1440×1205) — 41 texts

- My sessions
- This week · Next week · Past
- Sessions you host this week. Recording is available when your organization allows it.
- Frontend cohort · Recording
- Sat 28 · 8 of 8 attended · Done
- 9:00 AM – 1:00 PM, Studio A
- Office hours
- Sat 28 · 3 students joined · Done · Recording
- 2:00 PM – 4:00 PM, Mentor desks
- Frontend cohort
- Sun 29 · 7 of 8 attended · Done · Recording
- 9:00 AM – 1:00 PM, Studio A
- Frontend cohort
- Tue 1 · 8 expected · Today · Join
- 6:00 PM – 10:00 PM, Studio A
- Wed 2 · Project review · 4 expected · Upcoming · Details
- 6:00 PM – 8:00 PM, Focus room
- Thu 3 · Frontend cohort · 8 expected · Upcoming · Details
- 6:00 PM – 10:00 PM, Studio A

### Recording  `360:28736`  (1440×1205) — 54 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Google Drive, connected · Connected · Change folder · Disconnect
- ops@masar.academy → Cirvo Recordings / Masar Bootcamp / 2026 / 12
- Session · Host · Duration · Size · Upload
- Frontend stand-up · Open in Drive
- Dec 1 · Omar Haddad · 48 min · 612 MB · Uploaded
- Design critique · Uploading
- Layla Mansour · 1h 12m · 1.1 GB
- Dec 1 · 64%
- Backend office hours · Retrying
- Hany Fathy · 55 min · 720 MB
- Dec 1
- Attempt 2 of 5, next in 30s
- Evening track Q&A · Failed
- Omar Haddad · 1h 30m · 1.4 GB · Retry upload
- Dec 1 · Drive storage is full. Free up space, then retry.
- UI/UX studio · Open in Drive
- Dec 1 · Layla Mansour · 2h 5m · 2.0 GB · Uploaded
- Mentors meeting · Hany Fathy · 25 min · 310 MB
- Dec 1 · Queued

### My attendance  `360:28889`  (1440×1205) — 71 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Punctuality rate
- Sessions attended · Avg. lateness · Connected hours
- 96% · 22 / 23 · 1 min · 84h
- ▲ 2%
- December 2026 · Recent sessions
- Sat · Sun · Mon · Tue · Wed · Thu · Fri
- Frontend cohort, 9:00 AM
- 1 · 3 · 4 · 5 · 6 · 7 · Nov 29 · On time
- 2
- 8 · 9 · 10 · 11 · 12 · 13 · 14 · Office hours, 2:00 PM
- Nov 28 · On time
- 15 · 16 · 17 · 18 · 19 · 20 · 21
- Frontend cohort, 9:00 AM
- Late 4 min
- Nov 28
- 22 · 23 · 24 · 25 · 26 · 27 · 28
- Project review, 6:00 PM · On time
- 29 · 30 · 31 · Nov 26
- Excused · Partial · Absent · Late · On time
- Frontend cohort, 6:00 PM
- Nov 25 · Excused

### Recording  `360:29078`  (1440×1205) — 58 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Google Drive, connected · Connected · Change folder · Disconnect
- ops@masar.academy → Cirvo Recordings / Masar Bootcamp / 2026 / 12
- Session · Host · Duration · Size · Upload
- Frontend stand-up · Open in Drive
- Dec 1 · Omar Haddad · 48 min · 612 MB · Uploaded
- Design critique · Uploading
- Layla Mansour · 1h 12m · 1.1 GB
- Dec 1 · Disconnect Google Drive? · 64%
- New recordings will wait as Pending until you reconnect. Files already in Drive stay there.
- Backend office hours · Retrying
- Hany Fathy · 55 min · 720 MB
- Dec 1
- Attempt 2 of 5, next in 30s
- Keep Connected · Disconnect
- Evening track Q&A · Failed
- Omar Haddad · 1h 30m · 1.4 GB · Retry upload
- Dec 1 · Drive storage is full. Free up space, then retry.
- UI/UX studio · Open in Drive
- Dec 1 · Layla Mansour · 2h 5m · 2.0 GB · Uploaded
- Mentors meeting · Hany Fathy · 25 min · 310 MB
- Dec 1 · Queued

### Home  `360:29242`  (1440×1024) — 52 texts

- Good evening, Omar
- You have 2 sessions today and 8 students in the Frontend cohort.
- Your next session, in 25 min
- Frontend cohort, 6:00 PM – 10:00 PM · Join session · view students
- Studio A, 8 students expected, 10 min grace
- Your students present now · Late today · Your attendance this month · This week’s recordings
- 5 · 2 · 96% · 3
- of 8 · After grace · Minimum 80% · Uploaded to Drive
- Today’s sessions · Students needing follow-up · View all
- Office hours · Sara Nabil
- Done · SN · Late
- 2:00 PM – 4:00 PM, Mentor desks · Late 12 min twice this week
- Frontend cohort · Ziad Morsy
- 6:00 PM – 10:00 PM, Studio A · Next · ZM · 74% attendance, below the minimum · Below minimum
- Your students present now · Late today · Your attendance this month · This week’s recordings
- 5 · 2 · 96% · 3
- Mariam Tarek
- MT · Requested a review of Nov 28 attendance · Under review
- of 8 · After grace · Minimum 80% · Uploaded to Drive

### Student attendance  `360:29339`  (1440×1205) — 90 texts

- Students’ attendance
- Export CV
- Frontend cohort, today. Admins make changes; you can request one with a reason.
- Present · Late · Absent · Avg. connected
- 5 · 2 · 1 · 3h 12m
- of 8
- Student · Schedule · First join · Lateness · Connected · Status
- Sara Nabil · Request edit
- SN · 6:00 PM – 10:00 PM · 6:07 PM · 0 · 3h 40m · On time
- Student
- Mariam Tarek · 6:00 PM – 10:00 PM · — · Excused · Request edit
- MT · Student
- Ziad Morsy
- ZM · 6:00 PM – 10:00 PM · 6:22 PM · 12 min · 3h 18m · Late · Request edit
- Student
- Salma Reda · Request edit
- SR · 6:00 PM – 10:00 PM · — · Absent
- Student
- Nour Hassan · 6:00 PM – 10:00 PM · 6:05 PM · 0 · 1h 35m · Partial · Request edit
- NH · Student
- Farida Ali
- FA · 6:00 PM – 10:00 PM · 6:18 PM · 8 min · 3h 30m · Late · Request edit
- Student
- Youssef Kamal · Request edit
- YK · Student · 6:00 PM – 10:00 PM · 5:59 PM · 0 · 3h 55m · On time
- AS · Ahmed Samir · 6:00 PM – 10:00 PM · 6:01 PM · 0 · 3h 48m · On time · Request edit
- Student

---

## Student dashboard


### Virtual office  `360:40110`  (1440×1024) — 37 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Online · 14
- You are in
- Omar Haddad
- OH · Lobby
- Studio A
- Laila Mansour
- LM · Studio A
- Karim Saeed
- KS · Studio A
- Nour Hassan
- NH
- Studio A
- Ahmed Samir
- AS
- Lounge
- FA · Farida Aly
- Lounge
- Hany Fathy
- HF · Mentor desks
- Dina Fouad
- DF · Focus room
- MA · TG
- You · Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave

### Setting  `360:40298`  (1440×1024) — 30 texts

- Preferences
- Save change
- Organization rules that shape attendance and access.
- Attendance policy · Appearance & security
- Time zone · Grace period (min)
- Dark mode
- Africa/Cairo (UTC+2) · 10
- Arabic interface
- Heartbeat every (sec) · Minimum attendance
- 30 · 80% · Recording consent notice
- Shown to everyone when a recording starts
- Track idle time separately
- Shown as idle, not absent · Daily email summary
- 8:00 AM to 3 recipients
- Allow breaks
- Members can start and end a break · Two-step verification
- Soon
- Lateness alerts for mentors
- Danger zone
- Delete attendance data older than one year · Delete data
- This can’t be undone, and it’s recorded in the audit log.

### Virtual office  `360:40380`  (1440×1024) — 52 texts

- Virtual office
- Reset view · Invite
- Masar HQ · walk close to someone to start talking
- Create access link
- Guests never get a student or mentor identity.
- Online · 14
- You are in
- Omar Haddad · Lobby
- OH · Type · Room
- Studio A
- Laila Mansour
- LM
- Studio A · Expires · Participant cap
- Karim Saeed
- KS · Studio A · 06/16/26 · 20
- Nour Hassan
- NH · Studio A
- Host approval
- Ahmed Samir
- AS
- Lounge
- Farida Aly
- FA · Microphone
- Lounge
- HF · Hany Fathy
- Mentor desks
- Camera
- Dina Fouad
- DF · Focus room
- Screen share
- Chat
- MA · TG
- Cancel · Create link
- You · Tamer gad
- Move with WASD or click the floor. Drag to rotate, scroll to zoom.
- Leave

### Message  `360:40616`  (1440×1024) — 27 texts

- Messages
- Channels and direct messages
- Channels · # general
- general#
- 18:01 · Omar Haddad
- OH
- Frontend#
- Good evening everyone, Studio A is open for the standup.
- Mentors#
- Direct messages · SN · 18:03 · Sara Nabil18:03
- On my way, walking over now 🚶‍♀️
- LM · Laila Mansour
- SN · Sara Nabil
- HF · 18:10 · Laila Mansour
- Backend office hours moved to the Lounge today.
- Okay, I’ll come to you after the session
- Write a message · Send

### My schedules  `360:40679`  (1440×1024) — 36 texts

- My schedule
- This week · Next week
- Your weekly times in Cairo time. You’ll get a notification if anything changes.
- Sat 28 · Sun 29 · Mon 30 · Tue 1 · Wed 2 · Thu 3 · Fri 4
- 9 AM · Frontend cohort
- 9:00 AM – 1:00 PM
- 10 AM
- 11 AM
- 12 PM
- 1 PM
- 2 PM · Office hours (optional)
- 2:00 PM – 4:00 PM
- 3 PM
- 4 PM
- 5 PM
- 6 PM · Frontend cohort · Project review · Frontend cohort
- 6:00 PM – 10:00 PM · 6:00 PM – 8:00 PM · 6:00 PM – 10:00 PM
- 7 PM
- 8 PM
- 9 PM

### My schedules  `360:40756`  (1440×1024) — 77 texts

- My attendance
- Request review
- If a status looks wrong, request a review with a reason and it goes to the admin. · This month · Last month
- Attendance rate · On time · Late · Absent · Excused
- 92% · 17 · 2 · 1
- Above minimum
- December 2026 · Recent sessions
- Sat · Sun · Mon · Tue · Wed · Thu · Fri
- Frontend cohort, first join 8:58 AM
- Nov 29 · On time
- 1 · 2 · 3 · 4 · 5 · 6 · 7
- 8 · 9 · 10 · 11 · 12 · 13 · 14 · Frontend cohort, first join 9:12 AM
- Late 2 min · Review request sent
- Nov 28
- 15 · 16 · 17 · 18 · 19 · 20 · 21
- Project review, first join 6:03 PM
- On time
- Nov 26
- 22 · 23 · 24 · 25 · 26 · 27 · 28
- Frontend cohort, connected 1h 40m
- 29 · 30 · 31 · Nov 25 · Partial
- Excused · Partial · Absent · Late · On time
- Frontend cohort, no join
- Nov 24 · Absent

### Recording  `360:40963`  (1440×1024) — 54 texts

- Recordings
- Finished recordings upload to Google Drive automatically.
- Google Drive, connected
- Connected · Change folder · Disconnect
- ops@masar.academy → Cirvo Recordings / Masar Bootcamp / 2026 / 12
- Session · Host · Duration · Size · Upload
- Frontend stand-up
- Omar Haddad · 48 min · 612 MB · Uploaded · Open in Drive
- Dec 1
- Uploading
- Design critique
- Dec 1 · Layla Mansour · 1h 12m · 1.1 GB
- 64%
- Retrying
- Backend office hours
- Dec 1 · Hany Fathy · 55 min · 720 MB
- Attempt 2 of 5, next in 30s
- Evening track Q&A · Failed · Retry upload
- Dec 1 · Omar Haddad · 1h 30m · 1.4 GB · Drive storage is full. Free up space, then retry.
- UI/UX studio
- Layla Mansour · 2h 5m · 2.0 GB · Uploaded · Open in Drive
- Dec 1
- Mentors meeting
- Hany Fathy · 25 min · 310 MB · Queued
- Dec 1

### Home  `360:41116`  (1440×1024) — 48 texts

- Hi Sara
- Frontend cohort. Your mentor is Omar Haddad.
- Your next session, in 25 min
- Frontend cohort, 6:00 PM – 10:00 PM
- Enter the office
- Studio A with Omar Haddad, 10 min grace
- My attendance rate · Times late · Connected hours · Sessions left this week
- 92% · 2 · 71h · 3
- Above the 80% minimum · This month · of 76h scheduled
- My schedule today · Full schedule · New recordings
- From your mentor · All recordings
- Frontend cohort
- 6:00 PM – 10:00 PM, Studio A · Next · Omar Haddad · Frontend cohort, Nov 29 · watch
- OH · 2 hours ago · 4h
- Today we’ll review the dashboard project. Have the screen you’ll present ready before 6.
- Attendance counts from your first verified join. If your connection drops, just rejoin — time won’t be counted twice.
- Frontend cohort, Nov 28 · watch · Your students present now · Late today · Your attendance this month · This week’s recordings
- 3h 50m
- 5 · 2 · 96% · 3
- of 8 · After grace · Minimum 80% · Uploaded to Drive

---

## Prototype navigation (click targets)

66 distinct NAVIGATE/OVERLAY links (state-change variants omitted).

- About Cirvo → Feature [NAVIGATE/ON_CLICK] via "Features"
- About Cirvo → Help [NAVIGATE/ON_CLICK] via "Help"
- About Cirvo → Home page [NAVIGATE/ON_CLICK] via "Home"
- About Cirvo → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- About Cirvo → Secuirty [NAVIGATE/ON_CLICK] via "Security"
- Access Link → Virtual office [NAVIGATE/ON_CLICK] via "Create link"
- Contact → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Contact → Feature [NAVIGATE/ON_CLICK] via "Features"
- Contact → Help [NAVIGATE/ON_CLICK] via "Help"
- Contact → Home page [NAVIGATE/ON_CLICK] via "Home"
- Contact → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- Feature → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Feature → Help [NAVIGATE/ON_CLICK] via "Help"
- Feature → Home page [NAVIGATE/ON_CLICK] via "Home"
- Feature → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- Feature → Secuirty [NAVIGATE/ON_CLICK] via "Security"
- Help → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Help → Contact [NAVIGATE/ON_CLICK] via "Contact support"
- Help → Feature [NAVIGATE/ON_CLICK] via "Features"
- Help → Home page [NAVIGATE/ON_CLICK] via "Home"
- Help → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- Help → Secuirty [NAVIGATE/ON_CLICK] via "Security"
- Home page → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Home page → Feature [NAVIGATE/ON_CLICK] via "Features"
- Home page → Help [NAVIGATE/ON_CLICK] via "Help"
- Home page → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- Home page → Secuirty [NAVIGATE/ON_CLICK] via "Security"
- Members → Members [NAVIGATE/ON_CLICK] via "Close"
- Message → Admin (overview) [NAVIGATE/ON_CLICK] via "Overview"
- Pricing → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Pricing → Feature [NAVIGATE/ON_CLICK] via "Features"
- Pricing → Help [NAVIGATE/ON_CLICK] via "Help"
- Pricing → Home page [NAVIGATE/ON_CLICK] via "Home"
- Pricing → Secuirty [NAVIGATE/ON_CLICK] via "Security"
- Recording → Recording [NAVIGATE/ON_CLICK] via "Disconnect"
- Recording → Recording [NAVIGATE/ON_CLICK] via "Keep Connected"
- Reports → Admin (overview) [NAVIGATE/ON_CLICK] via "Overview"
- Reports → Reports [NAVIGATE/ON_CLICK] via "Close"
- Reports → Reports [NAVIGATE/ON_CLICK] via "Email schedule"
- Rooms → Rooms [NAVIGATE/ON_CLICK] via "Access rules"
- Rooms → Rooms [NAVIGATE/ON_CLICK] via "Cancel"
- Rooms → Rooms [NAVIGATE/ON_CLICK] via "New room"
- Rooms → Virtual office [NAVIGATE/ON_CLICK] via "go to room"
- Schedules → Admin (overview) [NAVIGATE/ON_CLICK] via "Overview"
- Schedules → Reports [NAVIGATE/ON_CLICK] via "Cancel"
- Secuirty → About Cirvo [NAVIGATE/ON_CLICK] via "About"
- Secuirty → Contact [NAVIGATE/ON_CLICK] via "Report an issue"
- Secuirty → Feature [NAVIGATE/ON_CLICK] via "Features"
- Secuirty → Help [NAVIGATE/ON_CLICK] via "Help"
- Secuirty → Home page [NAVIGATE/ON_CLICK] via "Home"
- Secuirty → Pricing [NAVIGATE/ON_CLICK] via "Pricing"
- Setting → Virtual office [NAVIGATE/ON_CLICK] via "Save change"
- Today’s attendance → Admin (overview) [NAVIGATE/ON_CLICK] via "Overview"
- Today’s attendance → Desktop - 18 [NAVIGATE/ON_CLICK] via "Export CV"
- Virtual office → Admin (overview) [NAVIGATE/ON_CLICK] via "Overview"
- Virtual office → Virtual office [NAVIGATE/ON_CLICK] via "Invite"
- authantication 1 → authantication 2 [NAVIGATE/ON_CLICK] via "Register your company"
- authantication 1 → authantication 6 [NAVIGATE/ON_CLICK] via "Forgot password?"
- authantication 4 → authantication 2 [NAVIGATE/ON_CLICK] via "Register your company"
- authantication 4 → authantication 6 [NAVIGATE/ON_CLICK] via "Forgot password?"
- authantication 5 → authantication 2 [NAVIGATE/ON_CLICK] via "Register your company"
- authantication 5 → authantication 6 [NAVIGATE/ON_CLICK] via "Forgot password?"
- authantication 6 → authantication 7 [NAVIGATE/ON_CLICK] via "Send code"
- authantication 7 → authantication 8 [NAVIGATE/ON_CLICK] via "Verify"
- authantication 8 → authantication 9 [NAVIGATE/ON_CLICK] via "Verifying…"
- authantication 9 → authantication 1 [NAVIGATE/ON_CLICK] via "back to sign in"
---

## ui kit page (components, states, tokens)

**Scale:** 130 top-level layers · 146,733 nodes · 10,267 text layers · 19,571 components · 2,184 component sets · 115 published-style entries. The bulk is an **icon library** (33 categories: Download/Upload, Date+Time, Editing, Dashboard, Arrows, Alert, Award, Add/Remove, Bookmark, AI, Business, Check, Buildings, Communications, PDF, Filter/Sorting, Files/Folders, Image/Camera, Layout, Login/Logout, Furnitures, Home, Notes/Tasks, Users, Security, Search, Maps, Menu, Settings, Community icons) — **icons contain no business logic and are not transcribed**.

### Design tokens (from the *Design System Documentation* frame, generated by "Tokens Wizard", last updated 11/22/2026)

- **Primary (violet) scale:** 50 #F0EFF5 · 100 #D7D5EC · 200 #AFAAE4 · 300 #786DDE · **500 #4F3FE3** · 600 #311FD7 · 700 #291AB1 · 800 #20148B · 900 #170F65 · 950 #110B4C · 1000 #0C0733. **Secondary (cyan/teal) scale** 25–1000 (#F9FAFB → #03171D, mid #33BFE6 / #0E7490). **Info/Action (blue) scale** (#F0F1F5 → #081028, mid #456AD4 / #2952C6). **Gray scale** (#FAFAFA, #F2F2F3, #DFE0E2 …). Logo gradient colors used in layers: burble #7E68FF → green #1AA5D3 → blue #2F8BFF.
- **Semantic:** text (primary, secondary, black, disabled, inverse, link, link-hover, on-success/warning/error/info), background (default, elevated, sunken, subtle), border (default, strong, subtle, focused), action (primary/secondary/ghost × default/hover/pressed/disabled), status (success/info/warning/danger).
- **Typography:** font family base **Plus Jakarta Sans** (documentation) — layers also reference **Inter** and **Manrope**; scale Title-1 72/88, Title-2 64/76, Title-3 56/68, H1 56/68, H2 48/58, H3 40/48, H4 32/38, H5 24/30, H6 20/24, Body-1 18/28, Body-2 16/24, Body-3 14/20, Label & Caption variants; weights thin→black.
- **Spacing/size:** 0,1,2,3,4,6,8,10,12,16,20,24,32,40,48,56,64,72,76,88. **Radius:** none, 2,4,6,8,12,16,20,24,32,40,48,64,80,96,128, full 9999. **Opacity:** 0–100 in 5% steps. **Effects:** elevation xs–2xl, inner sm/md, layer blur sm–xl, glass sm–xl, glow sm/md. **Themes:** Light (Dark mode listed as a user preference).

### Component sets (non-icon) and their variant states

- **Buttons** (top) — Instance right icon=INSTANCE_SWAP; Instance left icon=INSTANCE_SWAP; Text=TEXT; Right icon=BOOLEAN; Left icon=BOOLEAN; Instance=INSTANCE_SWAP; Size={32|40|48|56}; type={primary|secondary|text button}; state={normal|hover|press|disable}; shape={button|icon}; Color={Blue}
- **Text field** (Components) — Label=TEXT; Value=TEXT; Hint=TEXT; Show hint=BOOLEAN; State={Default|Focus|Filled|Error}
- **OTP digit** (Components) — Digit=TEXT; State={Empty|Filled|Focus|Success}
- **Step indicator** (Components) — Step={1|2|3}
- **Sidebar** (top) — Role={Admin|Mentor|Student}
- **Header** (top) — Role={Admin|Mentor|Student}
- **Nav item** (top) — Label=TEXT; Icon=INSTANCE_SWAP; Show count=BOOLEAN; Count=TEXT; State={Default|Hover|Active}

### Marketing copy that exists only in the ui kit (feature-tab and preview components)

**SECTION: Preview components**
- SA
- Lobby · Public · Lobby · Public · Lobby · Public · Lounge · Proximity audio · Lounge · Proximity audio
- SA · OM · LK · OM · LK · OM · AD
- SA · LK · HM · RJ · AD · HM · RJ
- Recording · Leave
- Focus room · Quiet · Focus room · Quiet
- MB
- TZ · MB

**COMPONENT_SET: Room / Mentor**
- Mentor Room A · Private · Mentor Room A · Private
- Yusuf, mentor · Nour, student · Yusuf, mentor · Nour, student

**FRAME: Product preview — arriving**
- Mentorship HQ, main floor · Recording · Today, 6:00 PM session
- Today’s session
- Lobby · Public · Mentor Room A · Private
- 9 · 2
- SA · OM · LK
- On time · Late
- Yusuf, mentor · Nour, student · 1
- Excused · Pending review
- Lounge · Proximity audio · Focus room · Quiet
- Online now
- MB
- HM · RJ · AD · TZ
- Yusuf A. · Mentor
- Nour K. · Student
- Rami J. · Away
- Sara A. · Student
- Leave
- Product preview with sample data.

**FRAME: Product preview**
- Mentorship HQ, main floor · Recording · Today, 6:00 PM session
- Today’s session
- Lobby · Public · Mentor Room A · Private
- OM · 9 · 2
- SA · LK
- On time · Late
- Yusuf, mentor · Nour, student · 1
- Excused · Pending review
- Lounge · Proximity audio · Focus room · Quiet
- TZ · MB · Online now
- HM · RJ · AD
- Yusuf A. · Mentor
- Nour K. · Student
- Rami J. · Away
- Sara A. · Student
- Leave
- Product preview with sample data.

**COMPONENT_SET: Build For**
- Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Bootcamps and academies
- Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Bootcamps and academies
- Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Bootcamps and academies
- Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Remote teams · Mentorship programs · Training centers · Bootcamps and academies · Remote teams · Mentorship programs · Training centers · Bootcamps and academies

**SECTION: Feature tabs components**
- Title
- Title
- Title
- Description
- Title
- Description
- Title
- Title
- Description
- Lobby · Meeting room · Lounge
- Meeting · Proximity audio
- Classroom
- + Add room
- Public · New room
- Lobby · Meeting room · Lounge
- Meeting · Proximity audio
- Classroom
- + Add room
- Public · New room

**FRAME: Section 2 — Avatars and live movement**
- Virtual office
- A place to be together, not just another call link.
- Walk up to a teammate and start talking. Step into a room for a focused meeting. See who’s around at a glance — the way an office works, without the commute.
- Customizable 2D office · Mentorship HQ · Live · 9 people
- Avatars and live movement
- Everyone sees the same office in real time. Movement is checked on the server, so nobody slips into rooms they shouldn’t.
- Lobby · Public · Meeting room · Meeting · Lounge · Proximity audio
- OM
- Yusuf · Nour
- You · LK
- Proximity audio · HM · RJ
- SA
- Meetings and screen sharing
- Public and private rooms
- Presence at a glance

**FRAME: Section 2 — Proximity audio**
- Virtual office
- A place to be together, not just another call link.
- Walk up to a teammate and start talking. Step into a room for a focused meeting. See who’s around at a glance — the way an office works, without the commute.
- Customizable 2D office · Mentorship HQ · Proximity audio
- Avatars and live movement
- Proximity audio
- Conversations start when you move close and fade when you walk away. No scheduling needed.
- HM · RJ
- Meetings and screen sharing
- Public and private rooms
- Presence at a glance

**FRAME: Section 2 — Meetings and screen sharing**
- Virtual office
- A place to be together, not just another call link.
- Walk up to a teammate and start talking. Step into a room for a focused meeting. See who’s around at a glance — the way an office works, without the commute.
- Customizable 2D office · Mentorship HQ · Mentor Room A
- Avatars and live movement
- Proximity audio
- Meetings and screen sharing
- Sara is presenting
- Public and private rooms
- Open spaces for everyone, private rooms for one-to-one mentoring. Access rules are enforced, not just hidden.
- Presence at a glance

**FRAME: Section 2 — Public and private rooms**
- Virtual office
- A place to be together, not just another call link.
- Walk up to a teammate and start talking. Step into a room for a focused meeting. See who’s around at a glance — the way an office works, without the commute.
- Customizable 2D office · Mentorship HQ · Private room
- Avatars and live movement
- Mentor Room A
- Proximity audio · Ask to join
- AD · YA
- NK
- Meetings and screen sharing
- 2 inside · private
- Public and private rooms
- Open spaces for everyone, private rooms for one-to-one mentoring. Access rules are enforced, not just hidden.
- Presence at a glance

**FRAME: Section 2 — Presence at a glance**
- Virtual office
- A place to be together, not just another call link.
- Walk up to a teammate and start talking. Step into a room for a focused meeting. See who’s around at a glance — the way an office works, without the commute.
- Customizable 2D office · Mentorship HQ · Online now
- Avatars and live movement
- YA · Yusuf Adel · Online
- Proximity audio
- NK · Nour Khalil · In a meeting
- Meetings and screen sharing
- RJ · Rami Jaber
- Away
- Public and private rooms
- Presence at a glance
- A live member list shows who’s online, away or in a meeting, kept separate from attendance records.

**SECTION: Table components**
- On time · Export CSV
- Nour K. · 5:58 PM · 2h 04m · On time
- Nour K. · 5:58 PM · 2h 04m · On time

**FRAME: Attendance table**
- Attendance, Tuesday
- Export CSV
- Evening cohort, starts 6:00 PM, 10 min grace
- Member · Joined · Connected · Status
- Nour K. · 5:58 PM · 2h 04m
- On time
- Omar M. · 6:07 PM · 1h 53m · On time
- Rami J. · 6:15 PM · 1h 41m · On time
- Lina K. · — · On time
- Adam D. · 6:02 PM · 48m · On time
- Sample data. Absent is only finalized after the session and its check window end.

**FRAME: Attendance table**
- Attendance, Tuesday
- Evening cohort, starts 6:00 PM, 10 min grace · Export CSV
- Member · Joined · Connected · Status
- Nour K. · 5:58 PM · 2h 04m · On time
- Omar M. · 6:07 PM · 1h 53m · On time
- Rami J. · 6:15 PM · 1h 41m · On time
- Lina K. · — · On time
- Adam D. · 6:02 PM · 48m
- On time
- Sample data. Absent is only finalized after the session and its check window end.

**SECTION: Auth components**
- cirvo
- Message

---

## UX page (images — transcribed by reading; the page has **0 text layers**)

The **ux** page contains 17 image layers: the Cirvo logo artwork (dark background, gradient "C" mark + wordmark "cirvo") and **16 case-study slides** (3840×2160 each). Slide numbers present: 1, 2, 3, 4, 5, 8, 9, 10, 11, 12, 13, 14, 15, 19, 20, 21.

### Slide 1 — Case study overview
Virtual Office: *"A web-based SaaS platform that creates one connected digital workspace for remote teams — collaboration, communication, attendance tracking and team management in a single environment."* **Problem:** remote teams rely on scattered tools for meetings, communication and attendance; inefficient workflows and heavy administrative effort; limited visibility into team activity and attendance. **Solution:** interactive virtual spaces, meetings and schedule management; attendance tracking and access to meeting recordings; centralized admin, organization workspaces and role-based access. Platform: Web Application · Business model: B2B SaaS · Focus: Virtual Collaboration & Attendance Management.

### Slide 2 — Business strategy
"B2B SaaS, built to scale": subscription-based model serving organizations that run remote teams and learning. **Target market:** educational institutions, training centers, remote organizations. **Pricing:** subscription-based tiers (proposed plans for different organization sizes). **Growth:** scalable & long-term.

### Slide 3 — Competitor comparison (Gather · Kumospace · SpatialChat)
Features all three have (✓): virtual workspace, avatars/movement, spatial audio, video meetings, screen sharing, custom rooms, private spaces, chat/messaging. **Gaps (highlighted):** Meeting recording (Gather ✓; others unclear), Attendance reports (unclear for all), Google Drive recording workflow (unclear for all), Organization-specific roles (Gather: member management; Kumospace: org settings; SpatialChat: access permissions).

### Slide 4 — SWOT
Strengths: all-in-one platform, interactive workspace, attendance reports, multi-tenant system. Weaknesses: complex UX, learning curve, technical complexity, unresolved decisions. Opportunities: remote work, online education, SaaS expansion, AI integrations. Threats: strong competitors, user resistance, infrastructure costs, security risks.

### Slide 5 — Stakeholder interview guide (6 themes × 3 questions)
01 Product vision (core vision; first problem; what makes it unique) · 02 Business goals (target customers; main objectives; revenue) · 03 Target users (primary users; top-priority group; biggest challenges) · 04 Product requirements (must-have features; first release; key workflows) · 05 Challenges & constraints (project risks; technical/operational limits; security requirements) · 06 Success metrics (how success is measured; KPIs; what makes it valuable).

### Slides 8–12 — Five personas
| Persona | Motivation | Goals | Pain points | Needs |
|---|---|---|---|---|
| **01 Organization Admin** (primary) | *Run the organization efficiently and track every operation with ease* | Manage members; organize schedules/sessions; track attendance reports; manage virtual spaces/rooms; control permissions | Hard to track every operation in one place; time lost on scheduling and attendance; slow access to reports; risk of members seeing data they shouldn't | Centralized dashboard; members management; attendance reports; schedule management; role & permissions management |
| **02 Senior / Mentor** | *Run sessions and connect with students without admin overhead* | Know session times; join easily; communicate with students; follow own attendance; record meetings when permitted | Hard to organize sessions/timings; unclear attendance status; hard to reach students inside workspace; no easy access to past session details | Personal schedule; easy meeting access; audio & video controls; attendance overview; permission-based recording |
| **03 Student / Member** | *Reach sessions, interact with others and track their commitment easily* | See schedule; join meetings easily; connect with mentor and peers; check own attendance; use platform without complex steps | Unclear session timings; hard to find the right room; not knowing recorded attendance; virtual tools feel complex at first | Simple dashboard; upcoming sessions; easy navigation; clear attendance status; simple onboarding |
| **04 Platform Super Admin** | *Keep the platform stable and manage all organizations efficiently* | Manage registered organizations; monitor platform usage; manage plans & global settings; monitor operational health; keep data secure and tenants isolated | Hard to monitor many organizations; need to track operational performance; managing global permissions and settings; resolving operational issues quickly | Global admin dashboard; organization management; platform usage analytics; system health monitoring; audit logs |
| **05 Guest** | *Reach the right space quickly, in as few steps as possible* | Enter easily; understand how to use the space; communicate within allowed limits; visit without creating an account if policy allows | Unclear entry steps; not knowing which permissions they have; hard to understand the virtual space; problems when the access link expires | Simple guest access; clear instructions; limited permissions; easy navigation; clear access status |

### Slide 13 — Empathy map (Organization Admin, provisional primary persona)
Says: "I need one platform to manage everything." / "I want to track attendance easily." / "I need clear reports about my team." / "Managing multiple tools takes too much time." Thinks: "Am I managing everything correctly?" / "How can I know who attended each session?" / "Can I trust the attendance records?" / "How can I keep organization data secure?" Does: adds/manages members; creates workspaces and rooms; assigns roles and permissions; creates/manages schedules; reviews attendance and reports; manages the Google Drive integration. Feels: frustrated by scattered workflows; concerned about inaccurate attendance; overwhelmed by complex management tasks; more confident when information is organized; reassured by clear permissions and secure data.

### Slide 14 — Organization Admin journey (6 stages)
| Stage | Goal | Actions | Touchpoints | Thinking | Emotion | Pain point | Opportunity | Outcome |
|---|---|---|---|---|---|---|---|---|
| 01 Login & Access | Sign in securely | Phone & password login | Login · Password Reset | "Let me in quickly." | Expectation | Unclear login errors | Simple auth & clear errors | Secure login |
| 02 Dashboard Overview | See org status | Reviews key stats | Dashboard · Sidebar | "What's happening?" | Curious | Information overload | Clear dashboard navigation | Clear org overview |
| 03 Member Management | Manage team members | Invites members & sets roles | Members · Invites · Roles | "Right access for all." | Focused | Complex permissions | Easy role-based access | Correct permissions |
| 04 Workspace Setup | Organize spaces & schedules | Creates rooms & schedules | Rooms · Schedule | "Ready before kickoff." | Frustrated | Schedule conflicts | Guided setup & scheduling | Ready workspace |
| 05 Attendance Monitoring | Track attendance | Reviews attendance logs | Attendance · Sessions | "Who really attended?" | Concerned | Inaccurate records | Live attendance view | Accurate attendance |
| 06 Reports & Recordings | Review reports & recordings | Views reports & uploads | Reports · Google Drive | "Are reports reliable?" | Satisfied | Failed uploads | Upload status in reports | Easy-access reports |

### Slide 15 — Information architecture ("Platform structure")
Main platform → **Authentication** (Login · Forgot Password · OTP · Invitations · Access Links) → five role branches. **Platform Super Admin:** Platform Overview, Organizations, Usage & Analytics, System Health, Global Settings, Audit Logs, Plans & Subscriptions (P1). **Organization Admin:** Dashboard, Members & Roles, Workspaces & Rooms, Schedule Management, Attendance & Reports, CSV Export, Recordings, Google Drive, Access Links, Settings, Audit Logs. **Senior/Mentor:** My Dashboard, My Schedule, Virtual Workspace, Session Details, My Attendance, Communication (P1). **Student/Member:** My Dashboard, My Schedule, Virtual Workspace, Join Session, My Attendance, Communication (P1). **Guest (dashed):** Guest Access, Guest Workspace, Authorized Room. All connect to the **Shared Virtual Workspace** (2D map & rooms, avatars & movement, presence, proximity audio, video & screen sharing). Footer: *Role-based navigation · Organization data isolation · Permission-based access.*

### Slide 19 — End-to-end user flow map (sections A–H)
See `FIGMA_BUSINESS_AUDIT.md` §3 for the narrative. Decision nodes: *Choose access method* (Guest link / Private link / Invitation / Login) → *Guest link valid?* → *Enter guest name* → *Approval required?* → *Host approves?* → *Assign limited guest permissions* → H·Guest workspace; *Link valid?* → *Enter phone & password*; *Invitation valid?* → *Existing account?* (no → *Create account*); *Forgot password?* → *Enter phone & receive OTP* → *OTP valid and not expired?* (no → *Show error/resend OTP*) → *Set and confirm new password*; *Login successful?* (no → *Show login error*) → *Create user session* → *Identify user role* → Super Admin/Org Admin → **A** · Mentor/Student → **C**. **A Admin management:** Platform Super Admin dashboard → global settings, manage organizations, usage & system monitoring, plans & subscriptions (P1); Organization Admin dashboard → Google Drive settings (→G), create/revoke access links, manage schedules (→B), manage members & invitations (→ assign roles & permissions), organization settings & policies, manage workspaces & 2D maps (→ create and manage rooms), attendance dashboard (→F). **B Schedule:** recurring/one-off → set days & repeat times / individual date & time → timezone & grace period → assign mentors & students → save & publish → *change needed?* (holiday/leave → add holiday or approved leave · extra session → add extra session · other exception → edit future schedule) → save change & audit log → *Schedule ready* → C·Sessions. **C Mentor & student journeys:** Student dashboard → review own attendance / collaborate with others / view personal schedule → open session details → join authorized session → D. Mentor dashboard → view personal schedule → open session details → join session; review own attendance; communicate with members (Messages/channels P1). **D Virtual workspace:** open virtual workspace → load 2D map & rooms → load avatar & online presence → move avatar → *Movement allowed?* (no → prevent restricted movement) → *Enter room?* → *Room permission granted?* (no → show access denied) → *Choose interaction* (collaboration · proximity audio · meeting video · screen sharing · interact with participants · *Connection lost?* → reconnect / leave session) → *Check feature permissions* (allowed → Continue session → E Attendance & G Recording; not allowed → disable restricted feature). **E Attendance:** collect session events → join/heartbeat/disconnect/reconnect/leave → calculate confirmed connected time → determine attendance status (window ended→Absent, within grace→On time, after grace→Late, incomplete→Partial, approved exception→Excused, needs verification→Pending review) → save attendance record → *Manual correction needed?* → *Admin authorized?* → enter correction reason → save correction in audit log → finalize attendance → F. **F Reports & export:** open attendance reports → filter by date/team/role/member/status/workspace → view summary & session details → *Export needed?* → export & download CSV → review report → H·Exit. **G Recording & Google Drive:** authorized host starts recording → show recording notice & collect consent → *Required consent obtained?* (no → No recording) → record session → finalize recording → *Google Drive connected?* (no → admin connects Google Drive → choose destination folder) → upload recording → *Upload successful?* (yes → status uploaded; temporary error → status retrying → re-upload; permanent/retry limit → status failed → *Retry manually?* (yes → upload again · no → keep failure in recording history)) → authorized users view recording → H·Exit. **H Exit:** enter guest workspace → select logout → end user session → End.

### Slides 20–21 — 30 low-fidelity wireframes (numbered in flow order)
Wireframes use **different sample data from the final UI**: Kuwait phone code **+965** and **Asia/Kuwait** timezone, "Nova Academy", "UX Design 101", prices **Starter $49/mo · Pro $199/mo · Enterprise Custom**. They show screens that **do not exist in the final UI** (marked ★).

| # | Screen | Content read |
|---|---|---|
| 01 ★ | Welcome & access method | "How do you want to join?" — **Log in** (phone number & password) · **I have an invitation** (accept invite & create account) · **Private workspace link** (open a link from your organization) · **Join as a guest** (limited access with a guest link) |
| 02 | Login | Welcome back; phone + password; "Incorrect phone number or password" (single generic error); Remember me; Forgot password?; Log in; "Have an invitation? Accept it here" |
| 03 | Forgot password | Registered phone number; "This phone number isn't valid" error state; Send code |
| 04 | OTP verification | **"We sent a 6-digit code to +965 •••• 4821"**; 6 boxes; "Code expired or incorrect. Try again or request a new one."; Verify; **Resend code in 00:42**; Cancel |
| 05 | Set new password | New + confirm; "Passwords don't match"; rules: **at least 8 characters · one number · one uppercase letter**; Save new password |
| 06 ★ | Accept invitation | "You're invited to join Nova Academy — Invited by Sara A. · Role: Student"; full name, phone, create password; **Create account & join**; "Already have an account? Log in" |
| 07 ★ | Invalid or expired link | "This link can't be used — The link is invalid, expired or has been revoked by your organization. Ask your organization admin for a new link, or log in if you already have an account." Go to login · Contact admin |
| 08 ★ | Guest entry & approval | "Join as a guest — Nova Academy · Open Day room"; Your name; "Guests have limited permissions"; **Request to join** → "Waiting for the host… The host will let you in shortly." Cancel |
| 09 ★ | **Super Admin dashboard** | Platform overview KPIs: **Organizations 128 · Active users 9,420 · Live sessions 312 · System health 99.9 %**; usage-over-time chart (last 30 days); **System status: API · Media servers · Recording upload · Storage** (Healthy/Degraded); recently added organizations (Plan, Members, Status); + New organization |
| 10 ★ | **Manage organizations** | Search; filters Plan / Status; table **Organization · Plan · Members · Created · Status (Active / Trial / Suspended) · Actions (View · Edit)**; + New organization |
| 11 ★ | **Plans & global settings** | Plan cards (Starter $49, Pro $199, Enterprise Custom; limits on members/workspaces/reports/recordings+Drive/SSO); **Edit plan**; Global settings: **Default language · Recording retention (90 days) · Session timeout (30 minutes)** |
| 12 | Organization Admin dashboard | Members 420 · Sessions today 18 · Attendance rate 92 % · Pending reviews 7; today's sessions (Live/Upcoming); Quick actions: Invite members · Create schedule · Access link · Open workspace; Attendance this week chart |
| 13 | Members & invitations | Invite members modal: phone numbers (one or more), **Role**, **Workspace**, "Roles control what each member can see and do." Cancel · Send invitations; list with Status Active/Invited (Resend)/Inactive |
| 14 | Workspaces, 2D maps & rooms | Map editor: rooms list with visibility (**Everyone · Mentors + students · Invite only · Admins**); tools **Select · Draw room · Place desk**; **Publish map**; + Add room |
| 15 | Create schedule | Schedule type **Recurring / One-off**; days; start/end time; timezone; grace period; Assign people (mentors, students/groups, room); **Save draft · Publish** |
| 16 | Schedule calendar & changes | Week view; **Change schedule: + Holiday / approved leave · + Extra session · Edit future sessions**; **Audit log** of schedule changes |
| 17 | Access links & settings | Links table (Link name, Type, Expires, **Uses**, Status, Copy · Revoke); **Organization settings & policies: Approval for guests (Required), Default role (Student)**; **Google Drive: Connected, account, Destination folder, Change folder** |
| 18 | Mentor dashboard | Next session (Join session · Session details · "24 students"); **My attendance 96 % — On time in 23 of 24 sessions**; my schedule this week; Messages (P1) |
| 19 | Student dashboard | Up next (Join session · Details, mentor name); **My attendance: On time 18 · Late 2 · Absent 1 — "Status updates after each session"**; upcoming sessions; **Who's online → Open workspace** |
| 20 ★ | **Session details** | Session title/week, Recurring, "Starts in 15 min", room, **Grace period 10 min**, mentor, participants (24), **"Recording — Host may record. You'll be asked for consent."**, description & materials, **Join session · Add to calendar** |
| 21 | Messages & channels (P1) | Channels (#ux-cohort, #mentors, #announcements) + direct messages; message composer |
| 22 | Virtual workspace · 2D map | "Main campus · 34 online"; toolbar **Mic · Camera · Share screen · Record · Leave**; rooms (Main hall, Room A, Room C 🔒, Lounge, Admin office 🔒); **People nearby; "Proximity audio on"** |
| 23 ★ | Meeting in a room | Screen-share stage + participant tiles; **● Recording** indicator; participants list (host marked); **Session chat** |
| 24 ★ | **Recording consent** | "**This session will be recorded.** Omar (host) wants to record this session. The recording is saved to the organization's Google Drive and only authorized members can view it. ☐ **I agree to be recorded** — Leave session · I agree" |
| 25 ★ | **Access denied & connection lost** | "**You can't enter Room C.** This room is invite-only. Ask the host for access. [Back to map] — Movement into restricted areas is blocked." / "**Connection lost** — Trying to reconnect… **Your attendance keeps counting for a short time.** [Reconnect] [Leave session]" |
| 26 | Attendance dashboard | Session-scoped: On time 18 · Late 3 · Partial 1 · Absent 1 · Pending review 1; table Member · Joined · Connected time · Status · **Action (Correct / Review)** |
| 27 ★ | **Attendance correction** | "Correct attendance — {member} · {session} · {date}": Current status (Late) → New status (Excused); **Reason (required)** e.g. "Approved medical leave"; "This change will be saved in the audit log with your name and time." Cancel · Save correction |
| 28 | Reports & export | Filters: Date · Team · Role · Member · Status · Workspace; summary chart; **Totals: Sessions 72 · Avg. attendance 91 % · Late arrivals 38 · Absences 12**; per-session Present/Late/Absent; **Export CSV** |
| 29 | Recordings | Table Session · Date · Duration · **Upload status (Uploaded / Retrying / Failed)** · Actions (View / Retry); Google Drive Connected + folder; **"Failed uploads — Failures are kept in recording history after retries run out."** |
| 30 ★ | Logout | "Log out? You'll leave any active session and be signed out of Virtual Office. **Stay · Log out**" |
