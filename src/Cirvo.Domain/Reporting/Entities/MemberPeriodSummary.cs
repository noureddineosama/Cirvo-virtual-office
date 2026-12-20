using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Reporting.Entities;

public sealed class MemberPeriodSummary : TenantEntity<MemberPeriodSummaryId>
{
    private MemberPeriodSummary()
    {
    }

    public MemberId MemberId { get; private set; }

    public SummaryPeriod Period { get; private set; }

    public DateOnly PeriodStart { get; private set; }

    public int SessionsScheduled { get; private set; }

    public int SessionsAttended { get; private set; }

    public decimal PunctualityPercent { get; private set; }

    public decimal AverageLatenessMinutes { get; private set; }

    public long ScheduledSeconds { get; private set; }

    public long ConnectedSeconds { get; private set; }

    public int LeftEarlyCount { get; private set; }

    public static MemberPeriodSummary Open(MemberId memberId, SummaryPeriod period, DateOnly periodStart) => new() { Id = MemberPeriodSummaryId.New(), MemberId = memberId, Period = period, PeriodStart = periodStart };

    public void Update(
        int sessionsScheduled,
        int sessionsAttended,
        decimal punctualityPercent,
        decimal averageLatenessMinutes,
        long scheduledSeconds,
        long connectedSeconds,
        int leftEarlyCount)
    {
        SessionsScheduled = sessionsScheduled;
        SessionsAttended = sessionsAttended;
        PunctualityPercent = punctualityPercent;
        AverageLatenessMinutes = averageLatenessMinutes;
        ScheduledSeconds = scheduledSeconds;
        ConnectedSeconds = connectedSeconds;
        LeftEarlyCount = leftEarlyCount;
    }
}
