using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Cirvo.Api.Contracts.Auth;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Members;
using Cirvo.Api.Contracts.Platform;
using Cirvo.Api.Contracts.Public;
using Cirvo.Api.Contracts.Teams;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Features.Members;
using Cirvo.Application.Features.Platform;
using Cirvo.Application.Features.Profile;
using FluentAssertions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.IntegrationTests;

/// <summary>
/// Phase 3 end-to-end onboarding, RBAC, platform review, bulk invitation, team/mentor, and tenant-isolation gate tests.
/// </summary>
public sealed class Phase3OnboardingAndTenancyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private const string Password = "Super-Secure-Password-2026!";

    [Fact]
    public async Task End_to_end_onboarding_register_approve_admin_signin_bulk_invite_student_signin()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var applicantPhone = "+201020000001";
        var studentPhone = "+201020000002";

        // 1. Public company registration request.
        var regResp = await client.PostAsJsonAsync(
            "/api/v1/public/company-registrations",
            new SubmitCompanyRegistrationRequest("Cairo Academy", "Omar Admin", applicantPhone, Password, "50-200", "2026-01"),
            ct);
        regResp.StatusCode.Should().Be(HttpStatusCode.Created);
        var regId = (await regResp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;

        // 2. Super Admin approves registration -> provisions Trial org (14 days), admin user, policies, workspace & rooms.
        var superAdminToken = CreatePlatformAdminToken();
        using var approveReq = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/platform/registrations/{regId}/approve");
        approveReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", superAdminToken);
        var approveResp = await client.SendAsync(approveReq, ct);
        approveResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var approved = (await approveResp.Content.ReadFromJsonAsync<ApprovedRegistrationDto>(JsonOpts, ct))!;
        approved.TrialEndsAt.Should().BeAfter(DateTimeOffset.UtcNow.AddDays(13));

        // 3. Org Admin signs in and fetches /api/v1/me bootstrap.
        var adminLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(applicantPhone, Password), ct);
        adminLogin.StatusCode.Should().Be(HttpStatusCode.OK);
        var adminAuth = (await adminLogin.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;

        using (var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/me"))
        {
            meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            var meResp = await client.SendAsync(meReq, ct);
            meResp.StatusCode.Should().Be(HttpStatusCode.OK);
            var me = (await meResp.Content.ReadFromJsonAsync<MeBootstrapDto>(JsonOpts, ct))!;
            me.Role.Should().Be("OrganizationAdmin");
            me.Organization.Should().NotBeNull();
            me.Organization!.Status.Should().Be("Trial");
            me.Permissions.Should().Contain(Permissions.MembersManage);
        }

        // 4. Org Admin creates a team and bulk-invites a student (with duplicate + invalid row handling).
        Guid teamId;
        using (var teamReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/teams"))
        {
            teamReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            teamReq.Content = JsonContent.Create(new CreateTeamRequest("Backend Cohort", "Fall 2026"));
            var teamResp = await client.SendAsync(teamReq, ct);
            teamResp.StatusCode.Should().Be(HttpStatusCode.Created);
            teamId = (await teamResp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        using (var inviteReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/members/invitations/bulk"))
        {
            inviteReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            inviteReq.Content = JsonContent.Create(new BulkInviteMembersRequest([studentPhone, studentPhone, "not-a-phone"], "Student", teamId));
            var inviteResp = await client.SendAsync(inviteReq, ct);
            inviteResp.StatusCode.Should().Be(HttpStatusCode.OK);
            var bulk = (await inviteResp.Content.ReadFromJsonAsync<BulkInvitationResultDto>(JsonOpts, ct))!;
            bulk.InvitedCount.Should().Be(1);
            bulk.SkippedCount.Should().Be(2);
        }

        // 5. Student retrieves invitation token from dev sink, accepts invitation, and signs in!
        var inviteToken = JsonElement.Parse(
            await (await client.GetAsync($"/api/v1/dev/last-otp?phone={Uri.EscapeDataString(studentPhone)}", ct)).Content.ReadAsStringAsync(ct))
            .GetProperty("code").GetString()!;

        var acceptResp = await client.PostAsJsonAsync(
            "/api/v1/members/invitations/accept",
            new AcceptInvitationRequest(inviteToken, "Sara Student", Password, "2026-01", "2026-01"),
            ct);
        acceptResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // Reusing single-use invitation token fails.
        var replayAccept = await client.PostAsJsonAsync(
            "/api/v1/members/invitations/accept",
            new AcceptInvitationRequest(inviteToken, "Sara Student", Password, "2026-01", "2026-01"),
            ct);
        replayAccept.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Student signs in and sees Student role in /api/v1/me.
        var studentLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(studentPhone, Password), ct);
        studentLogin.StatusCode.Should().Be(HttpStatusCode.OK);
        var studentAuth = (await studentLogin.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;

        using (var meReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/me"))
        {
            meReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentAuth.AccessToken);
            var me = (await (await client.SendAsync(meReq, ct)).Content.ReadFromJsonAsync<MeBootstrapDto>(JsonOpts, ct))!;
            me.Role.Should().Be("Student");
            me.Permissions.Should().Contain(Permissions.WorkspacesView).And.NotContain(Permissions.MembersManage);
        }

        // 6. Super Admin suspends org -> Org Admin cannot create new teams (403 org.cannot_create_content).
        using (var suspendReq = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/platform/organizations/{approved.OrganizationId}/suspend"))
        {
            suspendReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", superAdminToken);
            suspendReq.Content = JsonContent.Create(new ReasonRequest("Billing review"));
            (await client.SendAsync(suspendReq, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        using (var blockedTeamReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/teams"))
        {
            blockedTeamReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            blockedTeamReq.Content = JsonContent.Create(new CreateTeamRequest("Blocked Team"));
            (await client.SendAsync(blockedTeamReq, ct)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }
    }

    [Fact]
    public async Task Public_contact_and_sales_leads_are_captured()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();

        var contact = await client.PostAsJsonAsync(
            "/api/v1/public/contact",
            new SubmitContactLeadRequest("Nadia", "Delta School", "+201020000010", "nadia@delta.edu", "100-500", "Interested in pilot"),
            ct);
        contact.StatusCode.Should().Be(HttpStatusCode.Created);

        var sales = await client.PostAsJsonAsync(
            "/api/v1/public/sales-leads",
            new SubmitSalesLeadRequest("Karim", "+201020000011", "karim@uni.edu", "Institution plan inquiry"),
            ct);
        sales.StatusCode.Should().Be(HttpStatusCode.Created);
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
