using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Read model behind "On track / Watching / Below minimum / Under review", refreshed by a job.</summary>
public sealed class StudentStanding : TenantEntity<StudentStandingId>
{
    private StudentStanding()
    {
    }

    public MemberId MemberId { get; private set; }

    public TeamId? TeamId { get; private set; }

    public StandingPeriod Period { get; private set; }

    public DateOnly PeriodStart { get; private set; }

    public StudentStandingKind Standing { get; private set; }

    public decimal AttendancePercent { get; private set; }

    public DateTimeOffset ComputedAt { get; private set; }

    public static StudentStanding Compute(MemberId memberId, TeamId? teamId, StandingPeriod period, DateOnly periodStart, StudentStandingKind standing, decimal attendancePercent, DateTimeOffset now) => new()
    {
        Id = StudentStandingId.New(),
        MemberId = memberId,
        TeamId = teamId,
        Period = period,
        PeriodStart = periodStart,
        Standing = standing,
        AttendancePercent = attendancePercent,
        ComputedAt = now,
    };

    public void Update(StudentStandingKind standing, decimal attendancePercent, DateTimeOffset now)
    {
        Standing = standing;
        AttendancePercent = attendancePercent;
        ComputedAt = now;
    }
}
