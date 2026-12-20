using System.Globalization;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Reporting;

internal sealed class GetAdminDashboardQueryHandler(
    IReportingStore store,
    ITenantContext tenant,
    IQueryCache cache,
    TimeProvider clock)
    : IQueryHandler<GetAdminDashboardQuery, AdminDashboardDto>
{
    public async Task<Result<AdminDashboardDto>> Handle(GetAdminDashboardQuery request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var from = request.FromUtc ?? now.AddDays(-30);
        var to = request.ToUtc ?? now.AddDays(1);
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("Tenant not resolved.");
        var cacheKey = $"t:{tenantId.Value:N}:dashboard:admin:{from:yyyyMMdd}:{to:yyyyMMdd}";

        var dto = await cache.GetOrCreateAsync(
            cacheKey,
            async ct =>
            {
                var rows = await store.QueryAttendanceReportRowsAsync(from, to, null, null, includeOptional: false, ct);
                var presentNow = await store.CountPresentNowAsync(now, ct);
                var teams = await store.QueryTeamComparisonAsync(from, to, ct);

                var expected = rows.Count;
                var onTime = rows.Count(r => r.Status == AttendanceStatus.OnTime);
                var late = rows.Count(r => r.Status == AttendanceStatus.Late);
                var partial = rows.Count(r => r.Status == AttendanceStatus.PartialAttendance);
                var absent = rows.Count(r => r.Status == AttendanceStatus.Absent);
                var excused = rows.Count(r => r.Status == AttendanceStatus.Excused);
                var pending = rows.Count(r => r.Status == AttendanceStatus.PendingReview);
                var attended = onTime + late + partial + excused;
                var rate = expected == 0 ? 100m : Math.Round((decimal)attended * 100m / expected, 2);

                var teamDtos = teams.Select(t => new TeamComparisonDto(
                    t.TeamId,
                    t.TeamName,
                    t.Expected,
                    t.Present,
                    t.OnTime,
                    t.Late,
                    t.Absent,
                    t.Excused,
                    t.PendingReview,
                    t.Expected == 0 ? 100m : Math.Round((decimal)(t.Present + t.Excused) * 100m / t.Expected, 2),
                    (int)(t.ConnectedSeconds / 60))).ToList();

                return new AdminDashboardDto(presentNow, expected, onTime, late, absent, excused, pending, rate, teamDtos);
            },
            TimeSpan.FromSeconds(30),
            cancellationToken);

        return dto;
    }
}
