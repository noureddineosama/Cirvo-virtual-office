using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

internal static class SchedulingHelpers
{
    public static WeekDays ToWeekDayFlag(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => WeekDays.Monday,
        DayOfWeek.Tuesday => WeekDays.Tuesday,
        DayOfWeek.Wednesday => WeekDays.Wednesday,
        DayOfWeek.Thursday => WeekDays.Thursday,
        DayOfWeek.Friday => WeekDays.Friday,
        DayOfWeek.Saturday => WeekDays.Saturday,
        DayOfWeek.Sunday => WeekDays.Sunday,
        _ => WeekDays.None,
    };

    public static ScheduledSessionDto ToDto(Domain.Scheduling.Entities.ScheduledSession s) => new(
        s.Id.Value,
        s.RuleId?.Value,
        s.RuleVersionId?.Value,
        s.Kind,
        s.Title,
        s.TeamId?.Value,
        s.WorkspaceId?.Value,
        s.RoomId?.Value,
        s.StartsAtUtc,
        s.EndsAtUtc,
        s.TimeZoneId,
        s.GraceMinutes,
        s.CountsTowardAttendance,
        s.Status,
        s.VerificationWindowEndsAtUtc,
        s.FinalizedAt,
        s.CancelledReason);
}
