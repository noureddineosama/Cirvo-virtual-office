using System.Net;
using Cirvo.Application.Common.Constants;
using Hangfire.Dashboard;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// The job dashboard shows every tenant's jobs, so it is operator-only: the caller's IP must be on the allow-list AND the
/// caller must be an authenticated principal holding <c>platform.jobs.view</c>. Development may skip the permission (no sign-in
/// flow exists in a browser yet) but never the IP allow-list.
/// </summary>
internal sealed class HangfireDashboardAuthorization(IReadOnlyCollection<IPAddress> allowedAddresses, bool isDevelopment) : IDashboardAuthorizationFilter
{
    public const string Permission = "platform.jobs.view";

    public bool Authorize(DashboardContext context)
    {
        var http = context.GetHttpContext();
        var remote = http.Connection.RemoteIpAddress;
        if (remote is null || !allowedAddresses.Contains(remote))
        {
            return false;
        }

        if (isDevelopment)
        {
            return true;
        }

        return http.User.Identity?.IsAuthenticated == true && http.User.Claims.Any(c => c.Type == AuthClaimTypes.Permission && c.Value == Permission);
    }
}
