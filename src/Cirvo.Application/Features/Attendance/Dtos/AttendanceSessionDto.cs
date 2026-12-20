using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

public sealed record AttendanceSessionDto(
    Guid Id,
    Guid ScheduledSessionId,
    Guid MemberId,
    AttendanceStatus Status,
    DateTimeOffset? FirstVerifiedJoinAt,
    DateTimeOffset? LastLeftAt,
    int RawLatenessSeconds,
    int CountedLatenessSeconds,
    int ConnectedSeconds,
    int DisconnectedSeconds,
    int BreakSeconds,
    int IdleSeconds,
    int AudioSeconds,
    int VideoSeconds,
    int DisconnectCount,
    int LeftEarlySeconds,
    bool IsFinal,
    DateTimeOffset FinalizesAt,
    DateTimeOffset? FinalizedAt);
