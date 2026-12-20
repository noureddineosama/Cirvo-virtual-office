using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Append-only raw signal. The id is the idempotency key; <see cref="OccurredAt"/> is server time (client time is advisory).</summary>
public sealed class AttendanceEvent : TenantRecord<AttendanceEventId>
{
    private AttendanceEvent()
    {
    }

    public ScheduledSessionId ScheduledSessionId { get; private set; }

    public MemberId MemberId { get; private set; }

    public AttendanceEventType Type { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset? ClientReportedAt { get; private set; }

    public string? ConnectionId { get; private set; }

    public string Source { get; private set; } = "world-server";

    public string? PayloadJson { get; private set; }

    public static AttendanceEvent Record(AttendanceEventId eventId, ScheduledSessionId sessionId, MemberId memberId, AttendanceEventType type, DateTimeOffset serverTime, DateTimeOffset? clientTime, string? connectionId) => new()
    {
        Id = eventId,
        ScheduledSessionId = sessionId,
        MemberId = memberId,
        Type = type,
        OccurredAt = serverTime,
        ClientReportedAt = clientTime,
        ConnectionId = connectionId,
    };
}
