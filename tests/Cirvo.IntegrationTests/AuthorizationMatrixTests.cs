using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.IntegrationTests;

/// <summary>
/// The authorization-matrix harness. Every controller endpoint must have exactly one row in <see cref="Rows"/> saying who may call it;
/// the build fails for an endpoint without a row (no policy), a row without an endpoint (stale), or a row that disagrees with the
/// endpoint's real metadata. Later phases only add rows (permission and role columns arrive with RBAC in Phase 3).
/// </summary>
public class AuthorizationMatrixTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public enum Access
    {
        /// <summary>No token needed.</summary>
        Anonymous,

        /// <summary>Any valid token; tenant-scoped rules are enforced in the handler.</summary>
        Authenticated,
    }

    /// <summary>The matrix: <c>METHOD route</c> with <c>{version}</c> replaced by <c>1</c>.</summary>
    private static readonly Dictionary<string, Access> Rows = new()
    {
        ["GET /api/v1/ping"] = Access.Anonymous,
        ["POST /api/v1/pings"] = Access.Authenticated,
        ["GET /api/v1/pings/{id:guid}"] = Access.Authenticated,

        // Phase 2 — Identity & Authentication
        ["POST /api/v1/auth/login"] = Access.Anonymous,
        ["POST /api/v1/auth/refresh"] = Access.Anonymous,
        ["POST /api/v1/auth/logout"] = Access.Authenticated,
        ["POST /api/v1/auth/password/forgot"] = Access.Anonymous,
        ["POST /api/v1/auth/password/verify-otp"] = Access.Anonymous,
        ["POST /api/v1/auth/password/reset"] = Access.Anonymous,
        ["POST /api/v1/auth/password/change"] = Access.Authenticated,
        ["GET /api/v1/auth/sessions"] = Access.Authenticated,
        ["DELETE /api/v1/auth/sessions/{id:guid}"] = Access.Authenticated,
        ["DELETE /api/v1/auth/sessions"] = Access.Authenticated,
        ["POST /api/v1/auth/phone/change/request-otp"] = Access.Authenticated,
        ["POST /api/v1/auth/phone/change"] = Access.Authenticated,
        ["POST /api/v1/members/{id:guid}/revoke-sessions"] = Access.Authenticated,
        ["POST /api/v1/members/{id:guid}/phone/change"] = Access.Authenticated,

        // Phase 3 — Tenancy, RBAC, Onboarding & Platform
        ["GET /api/v1/me"] = Access.Authenticated,
        ["POST /api/v1/public/company-registrations"] = Access.Anonymous,
        ["POST /api/v1/public/contact"] = Access.Anonymous,
        ["POST /api/v1/public/sales-leads"] = Access.Anonymous,
        ["GET /api/v1/public/help-articles"] = Access.Anonymous,
        ["GET /api/v1/platform/registrations"] = Access.Authenticated,
        ["POST /api/v1/platform/registrations/{id:guid}/approve"] = Access.Authenticated,
        ["POST /api/v1/platform/registrations/{id:guid}/reject"] = Access.Authenticated,
        ["GET /api/v1/platform/organizations"] = Access.Authenticated,
        ["POST /api/v1/platform/organizations/{id:guid}/suspend"] = Access.Authenticated,
        ["POST /api/v1/platform/organizations/{id:guid}/reactivate"] = Access.Authenticated,
        ["GET /api/v1/platform/settings"] = Access.Authenticated,
        ["PUT /api/v1/platform/settings/{key}"] = Access.Authenticated,
        ["POST /api/v1/platform/support-access"] = Access.Authenticated,
        ["GET /api/v1/organization"] = Access.Authenticated,
        ["PATCH /api/v1/organization"] = Access.Authenticated,
        ["GET /api/v1/members"] = Access.Authenticated,
        ["PATCH /api/v1/members/{id:guid}/role"] = Access.Authenticated,
        ["POST /api/v1/members/{id:guid}/suspend"] = Access.Authenticated,
        ["POST /api/v1/members/{id:guid}/reactivate"] = Access.Authenticated,
        ["DELETE /api/v1/members/{id:guid}"] = Access.Authenticated,
        ["POST /api/v1/members/invitations/bulk"] = Access.Authenticated,
        ["GET /api/v1/members/invitations"] = Access.Authenticated,
        ["POST /api/v1/members/invitations/{id:guid}/resend"] = Access.Authenticated,
        ["DELETE /api/v1/members/invitations/{id:guid}"] = Access.Authenticated,
        ["POST /api/v1/members/invitations/accept"] = Access.Anonymous,
        ["GET /api/v1/teams"] = Access.Authenticated,
        ["POST /api/v1/teams"] = Access.Authenticated,
        ["POST /api/v1/teams/{id:guid}/members"] = Access.Authenticated,
        ["PUT /api/v1/teams/{id:guid}/mentor"] = Access.Authenticated,
        ["GET /api/v1/audit"] = Access.Authenticated,

        // Phase 4 — Workspaces, Rooms, Maps & Access Links
        ["GET /api/v1/workspaces"] = Access.Authenticated,
        ["POST /api/v1/workspaces"] = Access.Authenticated,
        ["PATCH /api/v1/workspaces/{id:guid}"] = Access.Authenticated,
        ["DELETE /api/v1/workspaces/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/workspaces/{id:guid}/rooms"] = Access.Authenticated,
        ["POST /api/v1/workspaces/{id:guid}/rooms"] = Access.Authenticated,
        ["PATCH /api/v1/workspaces/{id:guid}/rooms/{roomId:guid}"] = Access.Authenticated,
        ["DELETE /api/v1/workspaces/{id:guid}/rooms/{roomId:guid}"] = Access.Authenticated,
        ["POST /api/v1/workspaces/{id:guid}/maps"] = Access.Authenticated,
        ["POST /api/v1/workspaces/{id:guid}/maps/{mapVersionId:guid}/publish"] = Access.Authenticated,
        ["POST /api/v1/workspaces/guest-minutes"] = Access.Authenticated,
        ["POST /api/v1/access-links"] = Access.Authenticated,
        ["GET /api/v1/access-links"] = Access.Authenticated,
        ["DELETE /api/v1/access-links/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/access-links/status"] = Access.Anonymous,
        ["POST /api/v1/access-links/redeem"] = Access.Anonymous,
        ["GET /api/v1/access-links/guest-requests"] = Access.Authenticated,
        ["POST /api/v1/access-links/guest-requests/{id:guid}/approve"] = Access.Authenticated,
        ["POST /api/v1/access-links/guest-requests/{id:guid}/deny"] = Access.Authenticated,

        // Phase 5 — Scheduling
        ["GET /api/v1/schedules"] = Access.Authenticated,
        ["POST /api/v1/schedules"] = Access.Authenticated,
        ["PATCH /api/v1/schedules/{id:guid}"] = Access.Authenticated,
        ["DELETE /api/v1/schedules/{id:guid}"] = Access.Authenticated,
        ["POST /api/v1/schedules/materialize"] = Access.Authenticated,
        ["POST /api/v1/schedules/conflicts"] = Access.Authenticated,
        ["GET /api/v1/schedules/teams/{teamId:guid}/calendar"] = Access.Authenticated,
        ["GET /api/v1/sessions"] = Access.Authenticated,
        ["POST /api/v1/sessions"] = Access.Authenticated,
        ["POST /api/v1/sessions/{id:guid}/status"] = Access.Authenticated,
        ["GET /api/v1/sessions/{id:guid}/notes"] = Access.Authenticated,
        ["POST /api/v1/sessions/{id:guid}/notes"] = Access.Authenticated,
        ["GET /api/v1/holidays"] = Access.Authenticated,
        ["POST /api/v1/holidays"] = Access.Authenticated,
        ["DELETE /api/v1/holidays/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/absences"] = Access.Authenticated,
        ["POST /api/v1/absences"] = Access.Authenticated,
        ["POST /api/v1/absences/{id:guid}/decision"] = Access.Authenticated,
        ["GET /api/v1/me/schedule"] = Access.Authenticated,

        // Phase 6 — Attendance Engine
        ["POST /api/v1/attendance/events"] = Access.Authenticated,
        ["POST /api/v1/attendance/sessions/{sessionId:guid}/recalculate"] = Access.Authenticated,
        ["POST /api/v1/attendance/sessions/{sessionId:guid}/finalize"] = Access.Authenticated,
        ["GET /api/v1/attendance"] = Access.Authenticated,
        ["GET /api/v1/attendance/{id:guid}"] = Access.Authenticated,
        ["POST /api/v1/attendance/{id:guid}/adjustments"] = Access.Authenticated,
        ["GET /api/v1/attendance/corrections"] = Access.Authenticated,
        ["POST /api/v1/attendance/{id:guid}/corrections"] = Access.Authenticated,
        ["POST /api/v1/attendance/corrections/{id:guid}/review"] = Access.Authenticated,
        ["POST /api/v1/attendance/corrections/{id:guid}/withdraw"] = Access.Authenticated,
        ["GET /api/v1/attendance/standings"] = Access.Authenticated,

        // Phase 7 — Reporting, Dashboards & Notifications
        ["GET /api/v1/reports/dashboard/admin"] = Access.Authenticated,
        ["GET /api/v1/reports/dashboard/mentor"] = Access.Authenticated,
        ["GET /api/v1/reports/dashboard/student"] = Access.Authenticated,
        ["GET /api/v1/reports/attendance"] = Access.Authenticated,
        ["GET /api/v1/reports/attendance/export.csv"] = Access.Authenticated,
        ["POST /api/v1/reports/exports"] = Access.Authenticated,
        ["GET /api/v1/reports/exports"] = Access.Authenticated,
        ["GET /api/v1/reports/exports/{id:guid}/download"] = Access.Authenticated,
        ["GET /api/v1/reports/schedules"] = Access.Authenticated,
        ["POST /api/v1/reports/schedules"] = Access.Authenticated,
        ["DELETE /api/v1/reports/schedules/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/notifications"] = Access.Authenticated,
        ["POST /api/v1/notifications/{id:guid}/read"] = Access.Authenticated,
        ["POST /api/v1/notifications/read-all"] = Access.Authenticated,
        ["GET /api/v1/notifications/preferences"] = Access.Authenticated,
        ["PUT /api/v1/notifications/preferences"] = Access.Authenticated,
        ["GET /api/v1/notifications/deliveries"] = Access.Authenticated,

        // Phase 8 — World Server & Media
        ["POST /api/v1/realtime/ticket"] = Access.Authenticated,
        ["GET /api/v1/realtime/workspaces/{workspaceId:guid}/presence"] = Access.Authenticated,
        ["POST /api/v1/realtime/media/token"] = Access.Authenticated,
        ["POST /api/v1/realtime/media/moderate"] = Access.Authenticated,
        ["POST /api/v1/webhooks/livekit"] = Access.Anonymous,

        // Phase 9 — Recording & Google Drive
        ["GET /api/v1/recordings"] = Access.Authenticated,
        ["POST /api/v1/recordings/start"] = Access.Authenticated,
        ["POST /api/v1/recordings/{id:guid}/stop"] = Access.Authenticated,
        ["POST /api/v1/recordings/{id:guid}/consent"] = Access.Authenticated,
        ["GET /api/v1/recordings/{id:guid}/access"] = Access.Authenticated,
        ["POST /api/v1/recordings/{id:guid}/retry"] = Access.Authenticated,
        ["DELETE /api/v1/recordings/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/recordings/drive"] = Access.Authenticated,
        ["POST /api/v1/recordings/drive/connect"] = Access.Authenticated,
        ["POST /api/v1/recordings/drive/callback"] = Access.Authenticated,
        ["POST /api/v1/recordings/drive/disconnect"] = Access.Authenticated,

        // Phase 10 — Billing & Entitlements
        ["GET /api/v1/billing/plans"] = Access.Anonymous,
        ["GET /api/v1/billing/overview"] = Access.Authenticated,
        ["PUT /api/v1/billing/subscription/plan"] = Access.Authenticated,
        ["PUT /api/v1/billing/subscription/seats"] = Access.Authenticated,
        ["POST /api/v1/billing/subscription/status"] = Access.Authenticated,
        ["POST /api/v1/billing/invoices"] = Access.Authenticated,
        ["POST /api/v1/billing/invoices/{id:guid}/pay"] = Access.Authenticated,

        // Chat & Real-Time Messaging
        ["GET /api/v1/chat/channels"] = Access.Authenticated,
        ["POST /api/v1/chat/channels"] = Access.Authenticated,
        ["POST /api/v1/chat/channels/{id:guid}/members"] = Access.Authenticated,
        ["DELETE /api/v1/chat/channels/{id:guid}"] = Access.Authenticated,
        ["GET /api/v1/chat/channels/{id:guid}/messages"] = Access.Authenticated,
        ["POST /api/v1/chat/channels/{id:guid}/messages"] = Access.Authenticated,
        ["PATCH /api/v1/chat/channels/{id:guid}/messages/{messageId:guid}"] = Access.Authenticated,
        ["DELETE /api/v1/chat/channels/{id:guid}/messages/{messageId:guid}"] = Access.Authenticated,
        ["POST /api/v1/chat/channels/{id:guid}/read"] = Access.Authenticated,
    };

    private IEnumerable<(string Key, bool AllowsAnonymous, bool HasAuthorize)> Endpoints() =>
        factory.Services.GetServices<EndpointDataSource>().SelectMany(s => s.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .SelectMany(e =>
            {
                var methods = e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? [];
                var route = "/" + e.RoutePattern.RawText!.TrimStart('/').Replace("{version:apiVersion}", "1", StringComparison.Ordinal);
                return methods.Select(m => (
                    Key: $"{m} {route}",
                    AllowsAnonymous: e.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                    HasAuthorize: e.Metadata.GetOrderedMetadata<IAuthorizeData>().Any()));
            })
            .Distinct();

    [Fact]
    public void Every_endpoint_has_a_row_in_the_matrix_and_every_row_has_an_endpoint()
    {
        var actual = Endpoints().Select(e => e.Key).ToHashSet();

        actual.Except(Rows.Keys).Should().BeEmpty("a new endpoint needs a matrix row stating who may call it");
        Rows.Keys.Except(actual).Should().BeEmpty("stale matrix rows must be removed");
    }

    [Fact]
    public void Declared_access_matches_the_endpoint_metadata()
    {
        foreach (var endpoint in Endpoints())
        {
            var declared = Rows[endpoint.Key];
            if (declared == Access.Anonymous)
            {
                endpoint.AllowsAnonymous.Should().BeTrue($"{endpoint.Key} is declared anonymous");
            }
            else
            {
                endpoint.AllowsAnonymous.Should().BeFalse($"{endpoint.Key} is declared protected");
                endpoint.HasAuthorize.Should().BeTrue($"{endpoint.Key} needs [Authorize] (or a policy)");
            }
        }
    }

    [Fact]
    public async Task Protected_endpoints_answer_401_without_a_token_and_anonymous_ones_do_not()
    {
        var client = factory.CreateClient();
        foreach (var (key, access) in Rows)
        {
            var parts = key.Split(' ', 2);
            var url = parts[1]
                .Replace("{id:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{roomId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{mapVersionId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{teamId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{sessionId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{workspaceId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{messageId:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal)
                .Replace("{key}", "sample_key", StringComparison.Ordinal);
            using var request = new HttpRequestMessage(new HttpMethod(parts[0]), url);
            if (parts[0] is "POST" or "PUT" or "PATCH")
            {
                request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            }

            var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            if (access == Access.Authenticated)
            {
                response.StatusCode.Should().Be(HttpStatusCode.Unauthorized, key);
            }
            else
            {
                // Anonymous endpoints must not be rejected by JWT middleware (WWW-Authenticate challenge).
                // An anonymous endpoint like /auth/refresh may still return a handler-produced 401 ProblemDetails when no refresh cookie is present.
                var isJwtChallenge = response.StatusCode == HttpStatusCode.Unauthorized
                    && response.Headers.WwwAuthenticate.Any();
                isJwtChallenge.Should().BeFalse($"{key} is anonymous and must not trigger a Bearer auth challenge");
                if (!parts[1].Contains('{', StringComparison.Ordinal))
                {
                    response.StatusCode.Should().NotBe(HttpStatusCode.NotFound, $"{key} must be routable");
                }
            }
        }
    }
}
