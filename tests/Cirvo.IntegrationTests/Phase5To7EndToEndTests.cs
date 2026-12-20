using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Cirvo.Api.Contracts.Attendance;
using Cirvo.Api.Contracts.Auth;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Members;
using Cirvo.Api.Contracts.Public;
using Cirvo.Api.Contracts.Reporting;
using Cirvo.Api.Contracts.Scheduling;
using Cirvo.Api.Contracts.Teams;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Features.Attendance;
using Cirvo.Application.Features.Members;
using Cirvo.Application.Features.Notifications;
using Cirvo.Application.Features.Reporting;
using Cirvo.Application.Features.Scheduling;
using Cirvo.Domain.Enums;
using FluentAssertions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.IntegrationTests;

/// <summary>
/// End-to-end integration tests for Phases 5 (Scheduling), 6 (Attendance Engine),
/// and 7 (Reporting, Dashboards & Notifications) against real PostgreSQL + Redis.
/// </summary>
public sealed class Phase5To7EndToEndTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private const string Password = "Phase567-Strong-Password-2026!";

    [Fact]
    public async Task Scheduling_attendance_reporting_cohort_isolation_exports_and_notifications_work_end_to_end()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var adminPhone = "+201050000001";
        var mentorPhone = "+201050000002";
        var studentAPhone = "+201050000003";
        var studentBPhone = "+201050000004";

        // 1. Provision & approve organization
        var regResp = await client.PostAsJsonAsync(
            "/api/v1/public/company-registrations",
            new SubmitCompanyRegistrationRequest("Cairo Academy", "Tarek Admin", adminPhone, Password, "50-200", "2026-01"),
            ct);
        var regId = (await regResp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;

        using (var approve = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/platform/registrations/{regId}/approve"))
        {
            approve.Headers.Authorization = new AuthenticationHeaderValue("Bearer", CreatePlatformAdminToken());
            (await client.SendAsync(approve, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        var adminToken = await LoginAsync(client, adminPhone, ct);

        // 2. Create Cohort A and Cohort B, invite Mentor A, Student A (Cohort A), Student B (Cohort B)
        var cohortA = await CreateTeamAsync(client, adminToken, "Cohort A", ct);
        var cohortB = await CreateTeamAsync(client, adminToken, "Cohort B", ct);

        var (mentorToken, mentorMemberId) = await InviteAndAcceptAsync(client, adminToken, mentorPhone, "SeniorMentor", null, "Mentor A", ct);
        var (studentAToken, studentAMemberId) = await InviteAndAcceptAsync(client, adminToken, studentAPhone, "Student", cohortA, "Student A", ct);
        var (_, studentBMemberId) = await InviteAndAcceptAsync(client, adminToken, studentBPhone, "Student", cohortB, "Student B", ct);

        // Assign Mentor A to Cohort A only
        using (var assign = Authed(HttpMethod.Put, $"/api/v1/teams/{cohortA}/mentor", adminToken, new AssignTeamMentorRequest(mentorMemberId)))
        {
            (await client.SendAsync(assign, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // 3. Phase 5 — Create recurring schedule rule, holiday, materialize, optional office hours, and mentor note
        var targetDate = new DateOnly(2026, 7, 6); // Monday
        var holidayDate = new DateOnly(2026, 7, 8); // Wednesday

        using (var holReq = Authed(HttpMethod.Post, "/api/v1/holidays", adminToken, new CreateHolidayRequest("Mid-week Break", holidayDate, null)))
        {
            (await client.SendAsync(holReq, ct)).StatusCode.Should().Be(HttpStatusCode.Created);
        }

        Guid ruleId;
        using (var ruleReq = Authed(HttpMethod.Post, "/api/v1/schedules", adminToken, new CreateScheduleRuleRequest(
            "Core Cohort Session",
            ScheduleKind.CohortSession,
            ScheduleAudience.Team,
            cohortA,
            null,
            null,
            targetDate,
            WeekDays.Monday | WeekDays.Wednesday,
            new TimeOnly(18, 0),
            new TimeOnly(20, 0),
            "Africa/Cairo",
            GraceMinutes: 10,
            CountsTowardAttendance: true)))
        {
            var resp = await client.SendAsync(ruleReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            ruleId = (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        using (var matReq = Authed(HttpMethod.Post, "/api/v1/schedules/materialize", adminToken, new MaterializeScheduleRequest(DaysAhead: 7, StartDate: targetDate)))
        {
            var resp = await client.SendAsync(matReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var mat = await resp.Content.ReadFromJsonAsync<MaterializeSessionsResultDto>(JsonOpts, ct);
            // Monday 7/6 and Monday 7/13 materialized; Wednesday 7/8 skipped because of holiday!
            mat!.CreatedCount.Should().Be(2);
        }

        // Create optional OfficeHours session for Cohort A (reported separately)
        using (var optReq = Authed(HttpMethod.Post, "/api/v1/sessions", adminToken, new CreateOneOffSessionRequest(
            "Mentor Office Hours",
            ScheduleKind.OfficeHours,
            cohortA,
            null,
            null,
            targetDate,
            new TimeOnly(20, 30),
            new TimeOnly(21, 30),
            "Africa/Cairo",
            GraceMinutes: 10,
            CountsTowardAttendance: false)))
        {
            (await client.SendAsync(optReq, ct)).StatusCode.Should().Be(HttpStatusCode.Created);
        }

        // Create a session for Cohort B so we can test mentor cohort isolation in Phase 7
        Guid cohortBSessionId;
        using (var bReq = Authed(HttpMethod.Post, "/api/v1/sessions", adminToken, new CreateOneOffSessionRequest(
            "Cohort B Session",
            ScheduleKind.CohortSession,
            cohortB,
            null,
            null,
            targetDate,
            new TimeOnly(18, 0),
            new TimeOnly(20, 0),
            "Africa/Cairo",
            GraceMinutes: 10,
            CountsTowardAttendance: true)))
        {
            var resp = await client.SendAsync(bReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            cohortBSessionId = (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        // Verify GET /me/schedule separates required and optional sessions
        IReadOnlyList<ScheduledSessionDto> cohortASessions;
        using (var mySched = Authed(HttpMethod.Get, $"/api/v1/me/schedule?fromUtc={Uri.EscapeDataString("2026-07-05T00:00:00Z")}&toUtc={Uri.EscapeDataString("2026-07-15T00:00:00Z")}", studentAToken))
        {
            var resp = await client.SendAsync(mySched, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var sched = (await resp.Content.ReadFromJsonAsync<MyScheduleDto>(JsonOpts, ct))!;
            sched.RequiredSessions.Should().HaveCount(2);
            sched.OptionalSessions.Should().ContainSingle(s => s.Title == "Mentor Office Hours");
            cohortASessions = sched.RequiredSessions;
        }

        var sessionA = cohortASessions[0];

        // Mentor attaches a SessionNote
        using (var noteReq = Authed(HttpMethod.Post, $"/api/v1/sessions/{sessionA.Id}/notes", mentorToken, new AddSessionNoteRequest("Bring your architecture diagrams.")))
        {
            (await client.SendAsync(noteReq, ct)).StatusCode.Should().Be(HttpStatusCode.Created);
        }

        // Update schedule rule -> creates v2 without rewriting already materialized sessions
        using (var updRule = Authed(HttpMethod.Patch, $"/api/v1/schedules/{ruleId}", adminToken, new UpdateScheduleRuleRequest(
            "Core Cohort Session",
            new DateOnly(2026, 7, 20),
            WeekDays.Monday,
            new TimeOnly(19, 0),
            new TimeOnly(21, 0),
            "Africa/Cairo",
            15,
            true)))
        {
            (await client.SendAsync(updRule, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // 4. Phase 6 — Ingest attendance events (Student A joins 15 min late -> Late with 5 min counted; Student B joins 7 min after start -> OnTime)
        var lateJoin = sessionA.StartsAtUtc.AddMinutes(15);
        await IngestEventsAsync(client, adminToken, sessionA.Id, studentAMemberId, lateJoin, sessionA.EndsAtUtc, ct);

        // Cohort B session: Student B joins at +7 min -> OnTime
        var onTimeJoin = sessionA.StartsAtUtc.AddMinutes(7);
        await IngestEventsAsync(client, adminToken, cohortBSessionId, studentBMemberId, onTimeJoin, sessionA.EndsAtUtc, ct);

        // Finalize both sessions
        using (var finA = Authed(HttpMethod.Post, $"/api/v1/attendance/sessions/{sessionA.Id}/finalize", adminToken, new RecalculateAttendanceRequest(sessionA.EndsAtUtc.AddMinutes(35))))
        {
            (await client.SendAsync(finA, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        using (var finB = Authed(HttpMethod.Post, $"/api/v1/attendance/sessions/{cohortBSessionId}/finalize", adminToken, new RecalculateAttendanceRequest(sessionA.EndsAtUtc.AddMinutes(35))))
        {
            (await client.SendAsync(finB, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // Fetch Student A's attendance record
        AttendanceSessionDto studentAAttendance;
        using (var listAtt = Authed(HttpMethod.Get, $"/api/v1/attendance?scheduledSessionId={sessionA.Id}", studentAToken))
        {
            var resp = await client.SendAsync(listAtt, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var list = (await resp.Content.ReadFromJsonAsync<List<AttendanceSessionDto>>(JsonOpts, ct))!;
            studentAAttendance = list.Should().ContainSingle().Subject;
            studentAAttendance.Status.Should().Be(AttendanceStatus.Late);
            studentAAttendance.CountedLatenessSeconds.Should().Be(300);
            studentAAttendance.IsFinal.Should().BeTrue();
        }

        // Student A requests correction -> Org Admin approves -> writes adjustment & notifies Student A
        Guid correctionId;
        using (var corrReq = Authed(HttpMethod.Post, $"/api/v1/attendance/{studentAAttendance.Id}/corrections", studentAToken, new RequestCorrectionRequest(AttendanceStatus.OnTime, "Network outage at ISP")))
        {
            var resp = await client.SendAsync(corrReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            correctionId = (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        using (var reviewReq = Authed(HttpMethod.Post, $"/api/v1/attendance/corrections/{correctionId}/review", adminToken, new ReviewCorrectionRequest(Approve: true, "Approved after verifying ISP ticket")))
        {
            (await client.SendAsync(reviewReq, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // Verify Student A's attendance status updated to OnTime and adjustment recorded
        using (var detailReq = Authed(HttpMethod.Get, $"/api/v1/attendance/{studentAAttendance.Id}", studentAToken))
        {
            var detail = (await (await client.SendAsync(detailReq, ct)).Content.ReadFromJsonAsync<AttendanceSessionDetailDto>(JsonOpts, ct))!;
            detail.Session.Status.Should().Be(AttendanceStatus.OnTime);
            detail.Adjustments.Should().ContainSingle(a => a.PreviousStatus == AttendanceStatus.Late && a.NewStatus == AttendanceStatus.OnTime);
        }

        // 5. Phase 7 — Dashboards, role-scoped reports, CSV export, signed export job & notifications
        var fromQ = Uri.EscapeDataString("2026-07-01T00:00:00Z");
        var toQ = Uri.EscapeDataString("2026-07-31T23:59:59Z");

        using (var adminDash = Authed(HttpMethod.Get, $"/api/v1/reports/dashboard/admin?fromUtc={fromQ}&toUtc={toQ}", adminToken))
        {
            var resp = await client.SendAsync(adminDash, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var dash = (await resp.Content.ReadFromJsonAsync<AdminDashboardDto>(JsonOpts, ct))!;
            dash.Expected.Should().Be(2);
            dash.OnTime.Should().Be(2);
            dash.TeamsCompared.Should().HaveCount(2);
        }

        using (var mentorDash = Authed(HttpMethod.Get, $"/api/v1/reports/dashboard/mentor?fromUtc={fromQ}&toUtc={toQ}", mentorToken))
        {
            var resp = await client.SendAsync(mentorDash, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var dash = (await resp.Content.ReadFromJsonAsync<MentorDashboardDto>(JsonOpts, ct))!;
            dash.StudentsPresent.Should().Be(1);
        }

        using (var studentDash = Authed(HttpMethod.Get, $"/api/v1/reports/dashboard/student?fromUtc={fromQ}&toUtc={toQ}", studentAToken))
        {
            var resp = await client.SendAsync(studentDash, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var dash = (await resp.Content.ReadFromJsonAsync<StudentDashboardDto>(JsonOpts, ct))!;
            dash.MinimumRequiredPercent.Should().Be(80);
            dash.MeetsMinimum.Should().BeTrue();
        }

        // Mentor A MUST NOT see Cohort B's report!
        using (var forbiddenReport = Authed(HttpMethod.Get, $"/api/v1/reports/attendance?teamId={cohortB}&fromUtc={fromQ}&toUtc={toQ}", mentorToken))
        {
            (await client.SendAsync(forbiddenReport, ct)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // Mentor A's unfiltered report only contains Cohort A's student (never Student B)
        using (var mentorReport = Authed(HttpMethod.Get, $"/api/v1/reports/attendance?fromUtc={fromQ}&toUtc={toQ}", mentorToken))
        {
            var report = (await (await client.SendAsync(mentorReport, ct)).Content.ReadFromJsonAsync<AttendanceReportDto>(JsonOpts, ct))!;
            report.Rows.Should().ContainSingle(r => r.MemberId == studentAMemberId);
            report.Rows.Should().NotContain(r => r.MemberId == studentBMemberId);
        }

        // Streamed CSV export has exact required headers
        using (var csvReq = Authed(HttpMethod.Get, $"/api/v1/reports/attendance/export.csv?fromUtc={fromQ}&toUtc={toQ}", adminToken))
        {
            var resp = await client.SendAsync(csvReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var csv = await resp.Content.ReadAsStringAsync(ct);
            csv.Should().StartWith("member,team,scheduled_start,first_join,counted_lateness_min,connected_min,disconnects,status");
            csv.Should().Contain(studentAPhone);
            csv.Should().Contain(studentBPhone);
        }

        // Async export job with signed expiring URL (valid signature succeeds, tampered signature rejected)
        ExportJobDto exportJob;
        using (var expReq = Authed(HttpMethod.Post, "/api/v1/reports/exports", adminToken, new CreateExportJobRequest(
            new DateTimeOffset(2026, 7, 1, 0, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 7, 31, 23, 59, 59, TimeSpan.Zero))))
        {
            var resp = await client.SendAsync(expReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            exportJob = (await resp.Content.ReadFromJsonAsync<ExportJobDto>(JsonOpts, ct))!;
            exportJob.Status.Should().Be(ExportStatus.Ready);
            exportJob.DownloadUrl.Should().NotBeNullOrWhiteSpace();
        }

        using (var dlValid = Authed(HttpMethod.Get, exportJob.DownloadUrl!, adminToken))
        {
            var resp = await client.SendAsync(dlValid, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            (await resp.Content.ReadAsStringAsync(ct)).Should().Contain(studentAPhone);
        }

        using (var dlTampered = Authed(HttpMethod.Get, exportJob.DownloadUrl! + "tampered", adminToken))
        {
            (await client.SendAsync(dlTampered, ct)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // Notifications: Student A received schedule changed + lateness alert + correction decided notifications
        using (var notifReq = Authed(HttpMethod.Get, "/api/v1/notifications", studentAToken))
        {
            var resp = await client.SendAsync(notifReq, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var feed = (await resp.Content.ReadFromJsonAsync<NotificationFeedDto>(JsonOpts, ct))!;
            feed.UnreadCount.Should().BeGreaterThanOrEqualTo(2);
            feed.Items.Should().Contain(n => n.Type == NotificationType.CorrectionDecided);
        }

        using (var readAll = Authed(HttpMethod.Post, "/api/v1/notifications/read-all", studentAToken))
        {
            (await client.SendAsync(readAll, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        using (var notifAfter = Authed(HttpMethod.Get, "/api/v1/notifications", studentAToken))
        {
            var feed = (await (await client.SendAsync(notifAfter, ct)).Content.ReadFromJsonAsync<NotificationFeedDto>(JsonOpts, ct))!;
            feed.UnreadCount.Should().Be(0);
        }
    }

    private static async Task IngestEventsAsync(HttpClient client, string adminToken, Guid sessionId, Guid memberId, DateTimeOffset joinAt, DateTimeOffset endAt, CancellationToken ct)
    {
        var events = new List<IngestAttendanceEventRequest>
        {
            new(Guid.CreateVersion7(), sessionId, memberId, AttendanceEventType.Joined, joinAt, "c1", joinAt),
        };

        for (var t = joinAt.AddSeconds(30); t < endAt; t = t.AddSeconds(85))
        {
            events.Add(new IngestAttendanceEventRequest(Guid.CreateVersion7(), sessionId, memberId, AttendanceEventType.Heartbeat, t, "c1", t));
        }

        events.Add(new IngestAttendanceEventRequest(Guid.CreateVersion7(), sessionId, memberId, AttendanceEventType.Left, endAt, "c1", endAt));

        foreach (var ev in events)
        {
            using var req = Authed(HttpMethod.Post, "/api/v1/attendance/events", adminToken, ev);
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }

    private static async Task<string> LoginAsync(HttpClient client, string phone, CancellationToken ct)
    {
        var resp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(phone, Password), ct);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await resp.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!.AccessToken;
    }

    private static async Task<Guid> CreateTeamAsync(HttpClient client, string token, string name, CancellationToken ct)
    {
        using var req = Authed(HttpMethod.Post, "/api/v1/teams", token, new CreateTeamRequest(name, null));
        var resp = await client.SendAsync(req, ct);
        resp.StatusCode.Should().Be(HttpStatusCode.Created);
        return (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
    }

    private static async Task<(string AccessToken, Guid MemberId)> InviteAndAcceptAsync(
        HttpClient client,
        string adminToken,
        string phone,
        string roleCode,
        Guid? teamId,
        string fullName,
        CancellationToken ct)
    {
        using var invReq = Authed(HttpMethod.Post, "/api/v1/members/invitations/bulk", adminToken, new BulkInviteMembersRequest([phone], roleCode, teamId));
        var invResp = await client.SendAsync(invReq, ct);
        invResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var rawToken = JsonElement.Parse(
            await (await client.GetAsync($"/api/v1/dev/last-otp?phone={Uri.EscapeDataString(phone)}", ct)).Content.ReadAsStringAsync(ct))
            .GetProperty("code").GetString()!;

        var accResp = await client.PostAsJsonAsync(
            "/api/v1/members/invitations/accept",
            new AcceptInvitationRequest(rawToken, fullName, Password, "2026-01", "2026-01"),
            ct);
        accResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var token = await LoginAsync(client, phone, ct);

        using var listMembers = Authed(HttpMethod.Get, "/api/v1/members", adminToken);
        var page = (await (await client.SendAsync(listMembers, ct)).Content.ReadFromJsonAsync<JsonElement>(JsonOpts, ct))!;
        var memberId = page.GetProperty("items").EnumerateArray()
            .First(x => x.GetProperty("phoneE164").GetString() == phone)
            .GetProperty("memberId").GetGuid();

        return (token, memberId);
    }

    private static HttpRequestMessage Authed(HttpMethod method, string url, string token, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
        {
            req.Content = JsonContent.Create(body);
        }

        return req;
    }

    private static string CreatePlatformAdminToken() =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "cirvo",
            Audience = "cirvo-api",
            Claims = new Dictionary<string, object>
            {
                [AuthClaimTypes.Subject] = Guid.CreateVersion7().ToString(),
                [AuthClaimTypes.Permission] = Permissions.RoleMatrix["PlatformSuperAdmin"],
            },
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(ApiFactory.SigningKey)),
                SecurityAlgorithms.HmacSha256),
        });
}
