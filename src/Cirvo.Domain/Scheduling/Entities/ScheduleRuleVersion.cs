using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>"Repeats every week until you change it": effective from a date forward, never retroactive.</summary>
public sealed class ScheduleRuleVersion : TenantEntity<ScheduleRuleVersionId>
{
    private ScheduleRuleVersion()
    {
    }

    public ScheduleRule? Rule { get; private set; }

    public ScheduleRuleId RuleId { get; private set; }

    public int VersionNumber { get; private set; }

    public DateOnly EffectiveFrom { get; private set; }

    public WeekDays Days { get; private set; }

    public TimeOnly StartLocalTime { get; private set; }

    public TimeOnly EndLocalTime { get; private set; }

    public string TimeZoneId { get; private set; } = "UTC";

    public int GraceMinutes { get; private set; } = 10;

    /// <summary>Office hours may be optional; when false the session never lowers attendance %.</summary>
    public bool CountsTowardAttendance { get; private set; } = true;

    public static ScheduleRuleVersion Create(
        ScheduleRuleId ruleId,
        int versionNumber,
        DateOnly effectiveFrom,
        WeekDays days,
        TimeOnly start,
        TimeOnly end,
        string timeZoneId,
        int graceMinutes,
        bool countsTowardAttendance = true) => new()
        {
            Id = ScheduleRuleVersionId.New(),
            RuleId = ruleId,
            VersionNumber = Guard.AgainstOutOfRange(versionNumber, 1, int.MaxValue),
            EffectiveFrom = effectiveFrom,
            Days = days,
            StartLocalTime = start,
            EndLocalTime = end,
            TimeZoneId = Guard.AgainstNullOrWhiteSpace(timeZoneId),
            GraceMinutes = Guard.AgainstOutOfRange(graceMinutes, 0, 240),
            CountsTowardAttendance = countsTowardAttendance,
        };
}
