using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record MyScheduleDto(
    string TimeZoneId,
    DayOfWeek WeekStartsOn,
    IReadOnlyList<ScheduledSessionDto> RequiredSessions,
    IReadOnlyList<ScheduledSessionDto> OptionalSessions,
    IReadOnlyList<HolidayDto> Holidays,
    IReadOnlyList<AbsenceDto> ApprovedAbsences);
