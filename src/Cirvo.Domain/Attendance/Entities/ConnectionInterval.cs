using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Merged, non-overlapping interval folded from heartbeats (one row per interval, not per heartbeat).</summary>
public sealed class ConnectionInterval : TenantEntity<ConnectionIntervalId>
{
    private ConnectionInterval()
    {
    }

    public AttendanceSession? AttendanceSession { get; private set; }

    public AttendanceSessionId AttendanceSessionId { get; private set; }

    public IntervalKind Kind { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? EndedAt { get; private set; }

    public string? ConnectionId { get; private set; }

    public static ConnectionInterval Open(AttendanceSessionId attendanceSessionId, IntervalKind kind, DateTimeOffset startedAt, string? connectionId, DateTimeOffset? endedAt = null) => new()
    {
        Id = ConnectionIntervalId.New(),
        AttendanceSessionId = attendanceSessionId,
        Kind = kind,
        StartedAt = startedAt,
        EndedAt = endedAt,
        ConnectionId = connectionId,
    };

    public void Close(DateTimeOffset endedAt) => EndedAt = endedAt;
}
