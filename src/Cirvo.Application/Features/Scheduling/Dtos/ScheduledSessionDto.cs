using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ScheduledSessionDto(
    Guid Id,
    Guid? RuleId,
    Guid? RuleVersionId,
    ScheduleKind Kind,
    string Title,
    Guid? TeamId,
    Guid? WorkspaceId,
    Guid? RoomId,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    string TimeZoneId,
    int GraceMinutes,
    bool CountsTowardAttendance,
    SessionStatus Status,
    DateTimeOffset VerificationWindowEndsAtUtc,
    DateTimeOffset? FinalizedAt,
    string? CancelledReason);
