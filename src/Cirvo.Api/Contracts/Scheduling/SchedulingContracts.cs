using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Scheduling;

public sealed record CreateScheduleRuleRequest(
    string Name,
    ScheduleKind Kind,
    ScheduleAudience Audience,
    Guid? TeamId,
    Guid? WorkspaceId,
    Guid? RoomId,
    DateOnly EffectiveFrom,
    WeekDays Days,
    TimeOnly StartLocalTime,
    TimeOnly EndLocalTime,
    string? TimeZoneId = null,
    int? GraceMinutes = null,
    bool CountsTowardAttendance = true,
    IReadOnlyList<Guid>? MemberIds = null);

public sealed record UpdateScheduleRuleRequest(
    string? Name,
    DateOnly EffectiveFrom,
    WeekDays Days,
    TimeOnly StartLocalTime,
    TimeOnly EndLocalTime,
    string TimeZoneId,
    int GraceMinutes,
    bool CountsTowardAttendance = true);

public sealed record EndScheduleRuleRequest(string? Reason = null);

public sealed record MaterializeScheduleRequest(int DaysAhead = 14, DateOnly? StartDate = null);

public sealed record CreateOneOffSessionRequest(
    string Title,
    ScheduleKind Kind,
    Guid? TeamId,
    Guid? WorkspaceId,
    Guid? RoomId,
    DateOnly LocalDate,
    TimeOnly StartLocalTime,
    TimeOnly EndLocalTime,
    string? TimeZoneId = null,
    int? GraceMinutes = null,
    bool CountsTowardAttendance = true);

public sealed record TransitionSessionStatusRequest(SessionStatus NextStatus, string? Reason = null);

public sealed record AddSessionNoteRequest(string Body);

public sealed record CheckConflictsRequest(
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    Guid? TeamId = null,
    Guid? RoomId = null,
    Guid? ExcludeSessionId = null);

public sealed record CreateHolidayRequest(string Name, DateOnly Date, Guid? TeamId = null);

public sealed record RequestAbsenceRequest(Guid? MemberId, DateOnly FromDate, DateOnly ToDate, string? Reason = null);

public sealed record DecideAbsenceRequest(bool Approve);
