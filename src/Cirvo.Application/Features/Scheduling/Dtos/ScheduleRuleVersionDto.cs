using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ScheduleRuleVersionDto(
    Guid Id,
    int VersionNumber,
    DateOnly EffectiveFrom,
    WeekDays Days,
    TimeOnly StartLocalTime,
    TimeOnly EndLocalTime,
    string TimeZoneId,
    int GraceMinutes,
    bool CountsTowardAttendance);
