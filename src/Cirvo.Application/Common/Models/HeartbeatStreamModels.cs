using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Common.Models;

public sealed record HeartbeatStreamMessage(
    TenantId TenantId,
    AttendanceEventId EventId,
    ScheduledSessionId SessionId,
    MemberId MemberId,
    AttendanceEventType Type,
    DateTimeOffset ServerOccurredAt,
    DateTimeOffset? ClientReportedAt,
    string? ConnectionId,
    bool AudioActive = false,
    bool VideoActive = false,
    bool IdleActive = false);

public sealed record HeartbeatStreamRecord(string StreamEntryId, HeartbeatStreamMessage Message);
