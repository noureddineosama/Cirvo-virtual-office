using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Audited manual change. The original events and the previous result are kept in the snapshots.</summary>
public sealed class AttendanceAdjustment : TenantRecord<AttendanceAdjustmentId>
{
    private AttendanceAdjustment()
    {
    }

    public AttendanceSession? AttendanceSession { get; private set; }

    public AttendanceSessionId AttendanceSessionId { get; private set; }

    public AttendanceStatus PreviousStatus { get; private set; }

    public AttendanceStatus NewStatus { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public MemberId AdjustedByMemberId { get; private set; }

    public CorrectionRequestId? CorrectionRequestId { get; private set; }

    public string BeforeJson { get; private set; } = "{}";

    public string AfterJson { get; private set; } = "{}";

    public DateTimeOffset CreatedAt { get; private set; }

    public static AttendanceAdjustment Apply(AttendanceSessionId sessionId, AttendanceStatus previous, AttendanceStatus next, string reason, MemberId by, CorrectionRequestId? requestId, string beforeJson, string afterJson, DateTimeOffset now) => new()
    {
        Id = AttendanceAdjustmentId.New(),
        AttendanceSessionId = sessionId,
        PreviousStatus = previous,
        NewStatus = next,
        Reason = Guard.AgainstNullOrWhiteSpace(reason),
        AdjustedByMemberId = by,
        CorrectionRequestId = requestId,
        BeforeJson = beforeJson,
        AfterJson = afterJson,
        CreatedAt = now,
    };
}
