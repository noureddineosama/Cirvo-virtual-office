using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Cirvo.Api.Contracts.Auth;
using Cirvo.Api.Contracts.Common;
using Cirvo.Api.Contracts.Public;
using Cirvo.Api.Contracts.Workspaces;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Features.Platform;
using Cirvo.Application.Features.Workspaces;
using Cirvo.Domain.Enums;
using FluentAssertions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Cirvo.IntegrationTests;

/// <summary>
/// Phase 4 end-to-end tests: workspace/room/map CRUD, guest policy floor, restricted guest permissions,
/// private-link auth enforcement, neutral status responses, and concurrency-safe link cap enforcement.
/// </summary>
public sealed class Phase4WorkspacesAndAccessLinksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private const string Password = "Workspace-Strong-Password-2026!";

    [Fact]
    public async Task Workspaces_maps_guest_policy_floor_private_link_and_concurrent_caps_work_correctly()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();
        var adminPhone = "+201030000001";

        // Provision a fresh org via Phase 3 onboarding flow.
        var regResp = await client.PostAsJsonAsync(
            "/api/v1/public/company-registrations",
            new SubmitCompanyRegistrationRequest("Alex Virtual", "Mona Admin", adminPhone, Password, "20-50", "2026-01"),
            ct);
        var regId = (await regResp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;

        using (var approveReq = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/platform/registrations/{regId}/approve"))
        {
            approveReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", CreatePlatformAdminToken());
            (await client.SendAsync(approveReq, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        var adminAuth = (await (await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(adminPhone, Password), ct))
            .Content.ReadFromJsonAsync<AuthTokenResponse>(JsonOpts, ct))!;

        // 1. Create workspace, room, and map version (reject invalid map JSON schema, accept valid schema & publish).
        Guid workspaceId;
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/workspaces"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new CreateWorkspaceRequest("Engineering Floor", "engineering-floor"));
            var resp = await client.SendAsync(req, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            workspaceId = (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        Guid roomId;
        using (var req = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/workspaces/{workspaceId}/rooms"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new CreateRoomRequest("Standup Room", RoomType.Meeting, 15, RoomVisibility.MembersOnly, GuestsAllowed: true));
            var resp = await client.SendAsync(req, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            roomId = (await resp.Content.ReadFromJsonAsync<CreatedResponse>(JsonOpts, ct))!.Id;
        }

        using (var badMap = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/workspaces/{workspaceId}/maps"))
        {
            badMap.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            badMap.Content = JsonContent.Create(new CreateMapVersionRequest(20, 20, "{\"invalid\":true}"));
            (await client.SendAsync(badMap, ct)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        Guid mapId;
        using (var goodMap = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/workspaces/{workspaceId}/maps"))
        {
            goodMap.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            goodMap.Content = JsonContent.Create(new CreateMapVersionRequest(20, 20, "{\"tiles\":[{\"x\":0,\"y\":0}]}"));
            var resp = await client.SendAsync(goodMap, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            mapId = (await resp.Content.ReadFromJsonAsync<MapVersionDto>(JsonOpts, ct))!.Id;
        }

        using (var pubMap = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/workspaces/{workspaceId}/maps/{mapId}/publish"))
        {
            pubMap.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            (await client.SendAsync(pubMap, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // 2. Organization guest policy is the floor: default GuestApproval=Required overrides hostApprovalRequired=false!
        CreatedAccessLinkDto guestLink;
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/access-links"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new CreateAccessLinkRequest(AccessLinkType.PublicGuest, workspaceId, roomId, ExpiresInMinutes: 60, MaxUses: 2, HostApprovalRequired: false));
            var resp = await client.SendAsync(req, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.Created);
            guestLink = (await resp.Content.ReadFromJsonAsync<CreatedAccessLinkDto>(JsonOpts, ct))!;
            guestLink.HostApprovalRequired.Should().BeTrue("org guest policy is the floor");
        }

        // 3. Concurrency-safe cap enforcement: MaxUses = 2 redeemed concurrently by 6 callers -> EXACTLY 2 succeed!
        var concurrentTasks = Enumerable.Range(1, 6).Select(i =>
            client.PostAsJsonAsync("/api/v1/access-links/redeem", new RedeemAccessLinkRequest(guestLink.PlainToken, $"Guest {i}"), ct));
        var responses = await Task.WhenAll(concurrentTasks);
        responses.Count(r => r.StatusCode == HttpStatusCode.OK).Should().Be(2);
        responses.Count(r => r.StatusCode == HttpStatusCode.NotFound).Should().Be(4);

        // Status endpoint returns neutral 404 link.invalid for capped/spent AND unknown links alike.
        (await client.GetAsync($"/api/v1/access-links/status?token={Uri.EscapeDataString(guestLink.PlainToken)}", ct))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.GetAsync("/api/v1/access-links/status?token=completely-unknown-token", ct))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);

        // 4. Approve pending guest join request.
        using (var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/access-links/guest-requests"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            var list = (await (await client.SendAsync(req, ct)).Content.ReadFromJsonAsync<List<GuestJoinRequestDto>>(JsonOpts, ct))!;
            list.Should().HaveCount(2);

            using var approveGuest = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/access-links/guest-requests/{list[0].Id}/approve");
            approveGuest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            (await client.SendAsync(approveGuest, ct)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        // 5. Private workspace link gives NO bypass: anonymous user gets 401; same-org member gets 200.
        CreatedAccessLinkDto privateLink;
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/access-links"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new CreateAccessLinkRequest(AccessLinkType.PrivateWorkspace, workspaceId, null, ExpiresInMinutes: 60));
            privateLink = (await (await client.SendAsync(req, ct)).Content.ReadFromJsonAsync<CreatedAccessLinkDto>(JsonOpts, ct))!;
        }

        (await client.PostAsJsonAsync("/api/v1/access-links/redeem", new RedeemAccessLinkRequest(privateLink.PlainToken), ct))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/access-links/redeem"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new RedeemAccessLinkRequest(privateLink.PlainToken));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        }

        // 6. Passwordless link rejects TTL > 15 minutes.
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/access-links"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new CreateAccessLinkRequest(AccessLinkType.PasswordlessAccess, workspaceId, null, ExpiresInMinutes: 30));
            (await client.SendAsync(req, ct)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        // 7. Guest-minute metering works.
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/workspaces/guest-minutes"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminAuth.AccessToken);
            req.Content = JsonContent.Create(new RecordGuestMinutesRequest(25));
            var resp = await client.SendAsync(req, ct);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
            var meter = (await resp.Content.ReadFromJsonAsync<GuestMinutesResultDto>(JsonOpts, ct))!;
            meter.TotalMinutes.Should().Be(25);
        }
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
