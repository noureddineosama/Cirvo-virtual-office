using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Result row for one member in one scheduled session. Provisional until <see cref="IsFinal"/>.</summary>
public sealed class AttendanceSession : TenantAggregate<AttendanceSessionId>
{
    private AttendanceSession()
    {
    }

    private readonly List<ConnectionInterval> _intervals = [];

    public IReadOnlyCollection<ConnectionInterval> Intervals => _intervals;

    private readonly List<AttendanceAdjustment> _adjustments = [];

    public IReadOnlyCollection<AttendanceAdjustment> Adjustments => _adjustments;

    private readonly List<CorrectionRequest> _correctionRequests = [];

    public IReadOnlyCollection<CorrectionRequest> CorrectionRequests => _correctionRequests;

    public ScheduledSessionId ScheduledSessionId { get; private set; }

    public MemberId MemberId { get; private set; }

    public AttendanceStatus Status { get; private set; }

    public DateTimeOffset? FirstVerifiedJoinAt { get; private set; }

    public DateTimeOffset? LastLeftAt { get; private set; }

    public int RawLatenessSeconds { get; private set; }

    public int CountedLatenessSeconds { get; private set; }

    public int ConnectedSeconds { get; private set; }

    public int DisconnectedSeconds { get; private set; }

    public int BreakSeconds { get; private set; }

    public int IdleSeconds { get; private set; }

    public int AudioSeconds { get; private set; }

    public int VideoSeconds { get; private set; }

    public int DisconnectCount { get; private set; }

    public int LeftEarlySeconds { get; private set; }

    public bool IsFinal { get; private set; }

    public DateTimeOffset FinalizesAt { get; private set; }

    public DateTimeOffset? FinalizedAt { get; private set; }

    public static AttendanceSession Expect(ScheduledSessionId sessionId, MemberId memberId, DateTimeOffset finalizesAt) => new()
    {
        Id = AttendanceSessionId.New(),
        ScheduledSessionId = sessionId,
        MemberId = memberId,
        Status = AttendanceStatus.Scheduled,
        FinalizesAt = finalizesAt,
    };

    public void ApplyCalculation(
        AttendanceStatus status,
        DateTimeOffset? firstVerifiedJoinAt,
        DateTimeOffset? lastLeftAt,
        int rawLatenessSeconds,
        int countedLatenessSeconds,
        int connectedSeconds,
        int disconnectedSeconds,
        int breakSeconds,
        int idleSeconds,
        int audioSeconds,
        int videoSeconds,
        int disconnectCount,
        int leftEarlySeconds)
    {
        Status = status;
        FirstVerifiedJoinAt = firstVerifiedJoinAt;
        LastLeftAt = lastLeftAt;
        RawLatenessSeconds = rawLatenessSeconds;
        CountedLatenessSeconds = countedLatenessSeconds;
        ConnectedSeconds = connectedSeconds;
        DisconnectedSeconds = disconnectedSeconds;
        BreakSeconds = breakSeconds;
        IdleSeconds = idleSeconds;
        AudioSeconds = audioSeconds;
        VideoSeconds = videoSeconds;
        DisconnectCount = disconnectCount;
        LeftEarlySeconds = leftEarlySeconds;
    }

    public void ApplyManualStatus(AttendanceStatus status) => Status = status;

    public void MarkFinal(DateTimeOffset now)
    {
        IsFinal = true;
        FinalizedAt = now;
    }
}
