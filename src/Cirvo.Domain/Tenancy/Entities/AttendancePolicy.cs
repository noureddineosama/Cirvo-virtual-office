using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>Versioned attendance rules. A snapshot is copied onto each materialized session so history never changes.</summary>
public sealed class AttendancePolicy : TenantEntity<AttendancePolicyId>
{
    private AttendancePolicy()
    {
    }

    public int Version { get; private set; }

    public DateTimeOffset EffectiveFrom { get; private set; }

    public string TimeZoneId { get; private set; } = "UTC";

    public int GraceMinutes { get; private set; } = 10;

    public int HeartbeatSeconds { get; private set; } = 30;

    public int MinAttendancePercent { get; private set; } = 80;

    public int VerificationWindowMinutes { get; private set; } = 30;

    public int DisconnectGraceSeconds { get; private set; } = 90;

    public int EarlyJoinWindowMinutes { get; private set; } = 15;

    public bool TrackIdle { get; private set; }

    public bool AllowBreaks { get; private set; }

    public bool LatenessAlertsForMentors { get; private set; }

    public static AttendancePolicy Create(int version, DateTimeOffset effectiveFrom, string timeZoneId) => new()
    {
        Id = AttendancePolicyId.New(),
        Version = Guard.AgainstOutOfRange(version, 1, int.MaxValue),
        EffectiveFrom = effectiveFrom,
        TimeZoneId = Guard.AgainstNullOrWhiteSpace(timeZoneId),
    };
}
