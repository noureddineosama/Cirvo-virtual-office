using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Reporting.Entities;

/// <summary>Per-day rollup behind the admin dashboard (refreshed by jobs and events).</summary>
public sealed class DailyAttendanceSummary : TenantEntity<DailyAttendanceSummaryId>
{
    private DailyAttendanceSummary()
    {
    }

    public DateOnly Date { get; private set; }

    /// <summary>Null = whole organization.</summary>
    public TeamId? TeamId { get; private set; }

    public int Expected { get; private set; }

    public int Present { get; private set; }

    public int OnTime { get; private set; }

    public int Late { get; private set; }

    public int Absent { get; private set; }

    public int Excused { get; private set; }

    public int PendingReview { get; private set; }

    public long ConnectedSeconds { get; private set; }

    public static DailyAttendanceSummary Open(DateOnly date, TeamId? teamId) => new() { Id = DailyAttendanceSummaryId.New(), Date = date, TeamId = teamId };

    public void Update(int expected, int present, int onTime, int late, int absent, int excused, int pendingReview, long connectedSeconds)
    {
        Expected = expected;
        Present = present;
        OnTime = onTime;
        Late = late;
        Absent = absent;
        Excused = excused;
        PendingReview = pendingReview;
        ConnectedSeconds = connectedSeconds;
    }
}
