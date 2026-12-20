using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Cirvo.Api.Contracts.Auth;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Members;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Cirvo.IntegrationTests;

/// <summary>
/// End-to-end Phase 2 identity, authentication, OTP, refresh-token reuse detection, session revocation,
/// phone-change, rate-limit, and cross-tenant member isolation tests against real PostgreSQL 17 (with RLS) and Redis 7.
/// </summary>
public sealed class AuthenticationFlowTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string StrongPassword = "Correct-Horse-Battery-2026!";

    [Fact]
    public async Task Unregistered_phone_cannot_sign_in_and_returns_same_generic_error_as_wrong_password()
    {
        var ct = TestContext.Current.CancellationToken;
        var existingPhone = "+201010000001";
        await SeedUserAsync(existingPhone, StrongPassword, ApiFactory.TenantA);

        var client = factory.CreateClient();
        var unknownResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest("+201019999999", StrongPassword), ct);
        var wrongPwdResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(existingPhone, "Wrong-Password-2026!"), ct);

        unknownResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        wrongPwdResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var unknownJson = JsonDocument.Parse(await unknownResp.Content.ReadAsStringAsync(ct));
        var wrongPwdJson = JsonDocument.Parse(await wrongPwdResp.Content.ReadAsStringAsync(ct));

        unknownJson.RootElement.GetProperty("code").GetString().Should().Be("auth.invalid_credentials");
        wrongPwdJson.RootElement.GetProperty("code").GetString().Should().Be("auth.invalid_credentials");
    }

    [Fact]
    public async Task Pending_or_rejected_org_is_revealed_only_after_valid_credentials()
    {
        var ct = TestContext.Current.CancellationToken;
        var pendingOrgId = Guid.CreateVersion7();
        var rejectedOrgId = Guid.CreateVersion7();
        await SeedOrgWithStatusAsync(pendingOrgId, "PendingApproval");
        await SeedOrgWithStatusAsync(rejectedOrgId, "Rejected");

        var pendingPhone = "+201010000002";
        var rejectedPhone = "+201010000003";
        await SeedUserAsync(pendingPhone, StrongPassword, pendingOrgId);
        await SeedUserAsync(rejectedPhone, StrongPassword, rejectedOrgId);

        var client = factory.CreateClient();

        // Wrong password MUST NOT reveal org status.
        var badCreds = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(pendingPhone, "Wrong-Password-2026!"), ct);
        badCreds.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await ReadProblemCodeAsync(badCreds, ct)).Should().Be("auth.invalid_credentials");

        // Correct password reveals org status.
        var pendingResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(pendingPhone, StrongPassword), ct);
        pendingResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await ReadProblemCodeAsync(pendingResp, ct)).Should().Be("org.pending_approval");

        var rejectedResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(rejectedPhone, StrongPassword), ct);
        rejectedResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await ReadProblemCodeAsync(rejectedResp, ct)).Should().Be("org.rejected");
    }

    [Fact]
    public async Task Login_refresh_rotation_and_refresh_reuse_detection_revoke_entire_family()
    {
        var ct = TestContext.Current.CancellationToken;
        var phone = "+201010000004";
        await SeedUserAsync(phone, StrongPassword, ApiFactory.TenantA);

        var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            HandleCookies = false,
        });
        var loginResp = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(phone, StrongPassword, DeviceFingerprint: "dev-fp-1", DeviceLabel: "Chrome", TermsVersion: "2026-01", PrivacyVersion: "2026-01"),
            ct);

        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginBody = await loginResp.Content.ReadAsStringAsync(ct);
        loginBody.Should().NotContain("refreshToken", "refresh token must travel only in the HttpOnly cookie");

        var setCookie = loginResp.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("cirvo_refresh=", StringComparison.Ordinal));
        setCookie.Should().ContainEquivalentOf("httponly");
        setCookie.Should().ContainEquivalentOf("samesite=strict");
        setCookie.Should().ContainEquivalentOf("path=/api/v1/auth");
        var firstCookie = ExtractCookiePair(setCookie);

        var firstAuth = JsonSerializer.Deserialize<AuthTokenResponse>(loginBody, JsonOpts)!;
        firstAuth.AccessToken.Should().NotBeNullOrWhiteSpace();
        firstAuth.ExpiresInSeconds.Should().Be(600);

        // Rotate refresh token once -> succeeds and issues a new cookie.
        using var refreshReq1 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        refreshReq1.Headers.Add("Cookie", firstCookie);
        var refreshResp1 = await client.SendAsync(refreshReq1, ct);
        refreshResp1.StatusCode.Should().Be(HttpStatusCode.OK);
        var secondCookie = ExtractCookiePair(refreshResp1.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("cirvo_refresh=", StringComparison.Ordinal)));
        secondCookie.Should().NotBe(firstCookie);
        var secondAuth = (await refreshResp1.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;

        // Replay the SPENT first refresh token -> reuse detection MUST revoke the entire family + session!
        using var replayReq = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        replayReq.Headers.Add("Cookie", firstCookie);
        var replayResp = await client.SendAsync(replayReq, ct);
        replayResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // Now even the legitimate second refresh token is dead!
        using var refreshReq2 = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        refreshReq2.Headers.Add("Cookie", secondCookie);
        var refreshResp2 = await client.SendAsync(refreshReq2, ct);
        refreshResp2.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // And the previously issued access token is immediately rejected because its session was revoked.
        using var sessionsReq = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/sessions");
        sessionsReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secondAuth.AccessToken);
        var sessionsResp = await client.SendAsync(sessionsReq, ct);
        sessionsResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Forgot_password_always_answers_202_and_otp_reset_revokes_all_sessions()
    {
        var ct = TestContext.Current.CancellationToken;
        var phone = "+201010000005";
        await SeedUserAsync(phone, StrongPassword, ApiFactory.TenantA);

        var client = factory.CreateClient();

        // Sign in first to establish an active session.
        var loginResp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(phone, StrongPassword), ct);
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var activeAuth = (await loginResp.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;

        // Unknown phone also gets 202 Accepted (no enumeration).
        var unknownForgot = await client.PostAsJsonAsync("/api/v1/auth/password/forgot", new ForgotPasswordRequest("+201019999998"), ct);
        unknownForgot.StatusCode.Should().Be(HttpStatusCode.Accepted);

        // Known phone gets 202 Accepted and writes OTP to dev sink.
        var knownForgot = await client.PostAsJsonAsync("/api/v1/auth/password/forgot", new ForgotPasswordRequest(phone), ct);
        knownForgot.StatusCode.Should().Be(HttpStatusCode.Accepted);

        // Immediate resend hits 60s cooldown -> 429 with Retry-After.
        var resend = await client.PostAsJsonAsync("/api/v1/auth/password/forgot", new ForgotPasswordRequest(phone), ct);
        resend.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        resend.Headers.RetryAfter.Should().NotBeNull();

        // Retrieve OTP from non-production helper endpoint.
        var otpCode = JsonElement.Parse(await (await client.GetAsync($"/api/v1/dev/last-otp?phone={Uri.EscapeDataString(phone)}", ct)).Content.ReadAsStringAsync(ct))
            .GetProperty("code").GetString()!;
        otpCode.Should().HaveLength(6);

        // Verify OTP -> get single-use reset token.
        var verifyResp = await client.PostAsJsonAsync("/api/v1/auth/password/verify-otp", new VerifyOtpRequest(phone, otpCode), ct);
        verifyResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var verified = (await verifyResp.Content.ReadFromJsonAsync<VerifyOtpResponse>(JsonOpts, ct))!;

        // Reusing the same OTP fails.
        var replayOtp = await client.PostAsJsonAsync("/api/v1/auth/password/verify-otp", new VerifyOtpRequest(phone, otpCode), ct);
        replayOtp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Weak password (< 12 chars) is rejected.
        var weakReset = await client.PostAsJsonAsync("/api/v1/auth/password/reset", new ResetPasswordRequest(verified.ResetToken, "short11char"), ct);
        weakReset.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Valid reset succeeds.
        const string newPassword = "Brand-New-Strong-Password-2026!";
        var resetResp = await client.PostAsJsonAsync("/api/v1/auth/password/reset", new ResetPasswordRequest(verified.ResetToken, newPassword), ct);
        resetResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Reusing reset token fails.
        var replayReset = await client.PostAsJsonAsync("/api/v1/auth/password/reset", new ResetPasswordRequest(verified.ResetToken, newPassword), ct);
        replayReset.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Previously active session is immediately revoked!
        using var checkSession = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/sessions");
        checkSession.Headers.Authorization = new AuthenticationHeaderValue("Bearer", activeAuth.AccessToken);
        (await client.SendAsync(checkSession, ct)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // New password works for login.
        var newLogin = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(phone, newPassword), ct);
        newLogin.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Otp_locks_out_after_five_wrong_attempts()
    {
        var ct = TestContext.Current.CancellationToken;
        var phone = "+201010000006";
        await SeedUserAsync(phone, StrongPassword, ApiFactory.TenantA);

        var client = factory.CreateClient();
        (await client.PostAsJsonAsync("/api/v1/auth/password/forgot", new ForgotPasswordRequest(phone), ct))
            .StatusCode.Should().Be(HttpStatusCode.Accepted);

        for (var i = 0; i < 4; i++)
        {
            var attempt = await client.PostAsJsonAsync("/api/v1/auth/password/verify-otp", new VerifyOtpRequest(phone, "000000"), ct);
            attempt.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            (await ReadProblemCodeAsync(attempt, ct)).Should().Be("auth.otp_invalid");
        }

        var fifth = await client.PostAsJsonAsync("/api/v1/auth/password/verify-otp", new VerifyOtpRequest(phone, "000000"), ct);
        fifth.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ReadProblemCodeAsync(fifth, ct)).Should().Be("auth.otp_locked");
    }

    [Fact]
    public async Task Session_management_and_admin_revoke_enforce_tenant_isolation_and_permissions()
    {
        var ct = TestContext.Current.CancellationToken;
        var studentPhone = "+201010000007";
        var adminAPhone = "+201010000008";
        var adminBPhone = "+201010000009";

        var (_, studentMemberId) = await SeedUserAsync(studentPhone, StrongPassword, ApiFactory.TenantA);
        await SeedUserAsync(adminAPhone, StrongPassword, ApiFactory.TenantA, Permissions.MembersRevokeSessions, Permissions.MembersChangePhone);
        await SeedUserAsync(adminBPhone, StrongPassword, ApiFactory.TenantB, Permissions.MembersRevokeSessions, Permissions.MembersChangePhone);

        var client = factory.CreateClient();
        var studentAuth = await LoginAsync(client, studentPhone, StrongPassword, ct);
        var adminAAuth = await LoginAsync(client, adminAPhone, StrongPassword, ct);
        var adminBAuth = await LoginAsync(client, adminBPhone, StrongPassword, ct);

        // Student lists own sessions (cursor-paginated envelope).
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/sessions?limit=10"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentAuth.AccessToken);
            var resp = await client.SendAsync(req, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var page = await resp.Content.ReadFromJsonAsync<CursorPageResponse<SessionResponse>>(JsonOpts, ct);
            page.Should().NotBeNull();
            page!.NextCursor.Should().BeNull();
            page.Items.Should().ContainSingle().Which.IsCurrent.Should().BeTrue();
        }

        // Student without permission cannot revoke member sessions -> 403.
        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/members/{studentMemberId}/revoke-sessions"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentAuth.AccessToken);
            req.Content = JsonContent.Create(new RevokeMemberSessionsRequest("Unauthorized attempt"));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        // Admin in Tenant B gets 404 (not 403) when targeting Tenant A member -> RLS isolation!
        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/members/{studentMemberId}/revoke-sessions"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminBAuth.AccessToken);
            req.Content = JsonContent.Create(new RevokeMemberSessionsRequest("Cross-tenant probe"));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        // Admin in Tenant A revokes student sessions with reason -> 204 and student token is immediately rejected!
        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/members/{studentMemberId}/revoke-sessions"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAAuth.AccessToken);
            req.Content = JsonContent.Create(new RevokeMemberSessionsRequest("Lost device reported by student"));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/sessions"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", studentAuth.AccessToken);
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }

    [Fact]
    public async Task Self_service_and_admin_phone_change_work_end_to_end()
    {
        var ct = TestContext.Current.CancellationToken;
        var originalPhone = "+201010000010";
        var selfNewPhone = "+201010000011";
        var adminNewPhone = "+201010000012";
        var adminPhone = "+201010000013";

        var (_, memberId) = await SeedUserAsync(originalPhone, StrongPassword, ApiFactory.TenantA);
        await SeedUserAsync(adminPhone, StrongPassword, ApiFactory.TenantA, Permissions.MembersChangePhone);

        var client = factory.CreateClient();
        var userAuth = await LoginAsync(client, originalPhone, StrongPassword, ct);
        var adminAuth = await LoginAsync(client, adminPhone, StrongPassword, ct);

        // Step 1: Request OTP to new phone.
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/phone/change/request-otp"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", userAuth.AccessToken);
            req.Content = JsonContent.Create(new RequestPhoneChangeOtpRequest(selfNewPhone, StrongPassword));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.Accepted);
        }

        var otpCode = JsonElement.Parse(await (await client.GetAsync($"/api/v1/dev/last-otp?phone={Uri.EscapeDataString(selfNewPhone)}", ct)).Content.ReadAsStringAsync(ct))
            .GetProperty("code").GetString()!;

        // Step 2: Confirm self-service phone change.
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/phone/change"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", userAuth.AccessToken);
            req.Content = JsonContent.Create(new ChangePhoneRequest(selfNewPhone, StrongPassword, otpCode));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // Step 3: Admin changes member phone with reason -> revokes sessions!
        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/members/{memberId}/phone/change"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new AdminChangeMemberPhoneRequest(adminNewPhone, "Verified SIM replacement at front desk"));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // User's old session is revoked, and user can now log in with adminNewPhone.
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/sessions"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", userAuth.AccessToken);
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        var loginWithNewPhone = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(adminNewPhone, StrongPassword), ct);
        loginWithNewPhone.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_rate_limit_returns_429_with_retry_after_header()
    {
        var ct = TestContext.Current.CancellationToken;
        var phone = "+201010000014";
        var client = factory.CreateClient();

        HttpResponseMessage? last = null;
        for (var i = 0; i < 12; i++)
        {
            last = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(phone, "Wrong-Password-2026!"), ct);
            if (last.StatusCode == HttpStatusCode.TooManyRequests)
            {
                break;
            }
        }

        last.Should().NotBeNull();
        last!.StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
        last.Headers.RetryAfter.Should().NotBeNull();
    }

    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private static string ExtractCookiePair(string setCookieHeader) =>
        setCookieHeader.Split(';', 2)[0];

    private static async Task<string?> ReadProblemCodeAsync(HttpResponseMessage response, CancellationToken ct) =>
        JsonElement.Parse(await response.Content.ReadAsStringAsync(ct)).GetProperty("code").GetString();

    private static async Task<AuthTokenResponse> LoginAsync(HttpClient client, string phone, string password, CancellationToken ct)
    {
        var resp = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(phone, password), ct);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await resp.Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;
    }

    private async Task SeedOrgWithStatusAsync(Guid orgId, string status)
    {
        await using var conn = new NpgsqlConnection(factory.OwnerConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "INSERT INTO app.organizations (id,name,slug,status,time_zone_id,language,week_starts_on,settings_json,created_at) VALUES (@id,@name,@slug,@status,'UTC','en',6,'{}',now())",
            conn);
        cmd.Parameters.AddWithValue("id", orgId);
        cmd.Parameters.AddWithValue("name", $"Org {orgId:N}");
        cmd.Parameters.AddWithValue("slug", $"org-{orgId:N}");
        cmd.Parameters.AddWithValue("status", status);
        await cmd.ExecuteNonQueryAsync();
    }

    private async Task<(Guid UserId, Guid MemberId)> SeedUserAsync(string phoneE164, string password, Guid orgId, params string[] permissions)
    {
        var hasher = factory.Services.GetRequiredService<IPasswordHasher>();
        var hash = hasher.Hash(password);
        var userId = Guid.CreateVersion7();
        var memberId = Guid.CreateVersion7();
        var roleId = Guid.CreateVersion7();

        await using var conn = new NpgsqlConnection(factory.OwnerConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await using (var set = new NpgsqlCommand("SELECT set_config('app.tenant_id', @t, true)", conn, tx))
        {
            set.Parameters.AddWithValue("t", orgId.ToString());
            await set.ExecuteNonQueryAsync();
        }

        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO app.users (id,phone_e164,full_name,password_hash,status,phone_verified_at,created_at) VALUES (@id,@phone,'Test User',@hash,'Active',now(),now())",
            conn, tx))
        {
            cmd.Parameters.AddWithValue("id", userId);
            cmd.Parameters.AddWithValue("phone", phoneE164);
            cmd.Parameters.AddWithValue("hash", hash);
            await cmd.ExecuteNonQueryAsync();
        }

        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO app.roles (id,code,name,is_platform_scope,created_at) VALUES (@id,@code,@name,false,now())",
            conn, tx))
        {
            cmd.Parameters.AddWithValue("id", roleId);
            cmd.Parameters.AddWithValue("code", $"role_{roleId:N}");
            cmd.Parameters.AddWithValue("name", "Test Role");
            await cmd.ExecuteNonQueryAsync();
        }

        foreach (var perm in permissions)
        {
            var permId = Guid.CreateVersion7();
            await using (var cmd = new NpgsqlCommand(
                """
                INSERT INTO app.permissions (id,code,description,created_at) VALUES (@id,@code,@code,now())
                ON CONFLICT (code) DO UPDATE SET code = EXCLUDED.code
                RETURNING id;
                """,
                conn, tx))
            {
                cmd.Parameters.AddWithValue("id", permId);
                cmd.Parameters.AddWithValue("code", perm);
                permId = (Guid)(await cmd.ExecuteScalarAsync())!;
            }

            await using var link = new NpgsqlCommand(
                "INSERT INTO app.role_permissions (role_id,permission_id) VALUES (@r,@p) ON CONFLICT DO NOTHING",
                conn, tx);
            link.Parameters.AddWithValue("r", roleId);
            link.Parameters.AddWithValue("p", permId);
            await link.ExecuteNonQueryAsync();
        }

        await using (var cmd = new NpgsqlCommand(
            "INSERT INTO app.organization_members (id,tenant_id,user_id,role_id,status,joined_at,created_at) VALUES (@id,@t,@u,@r,'Active',now(),now())",
            conn, tx))
        {
            cmd.Parameters.AddWithValue("id", memberId);
            cmd.Parameters.AddWithValue("t", orgId);
            cmd.Parameters.AddWithValue("u", userId);
            cmd.Parameters.AddWithValue("r", roleId);
            await cmd.ExecuteNonQueryAsync();
        }

        await tx.CommitAsync();
        return (userId, memberId);
    }
}
