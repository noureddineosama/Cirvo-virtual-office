using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Models;

public sealed record AttendanceReportRow(
    Guid AttendanceSessionId,
    Guid ScheduledSessionId,
    Guid MemberId,
    string MemberName,
    Guid? TeamId,
    string TeamName,
    DateTimeOffset ScheduledStartUtc,
    DateTimeOffset ScheduledEndUtc,
    DateTimeOffset? FirstJoinUtc,
    int CountedLatenessMinutes,
    int ConnectedMinutes,
    int Disconnects,
    AttendanceStatus Status,
    bool CountsTowardAttendance,
    bool IsFinal);

public sealed record TeamAttendanceAggregate(
    Guid TeamId,
    string TeamName,
    int Expected,
    int Present,
    int OnTime,
    int Late,
    int Absent,
    int Excused,
    int PendingReview,
    long ConnectedSeconds);
