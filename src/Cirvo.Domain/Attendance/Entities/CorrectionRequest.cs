using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Entities;

/// <summary>Mentor "Request edit" / student "Request review" → admin queue.</summary>
public sealed class CorrectionRequest : TenantAggregate<CorrectionRequestId>
{
    private CorrectionRequest()
    {
    }

    public AttendanceSession? AttendanceSession { get; private set; }

    public AttendanceSessionId AttendanceSessionId { get; private set; }

    public MemberId RequesterMemberId { get; private set; }

    public AttendanceStatus CurrentStatus { get; private set; }

    public AttendanceStatus RequestedStatus { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public CorrectionState State { get; private set; }

    public MemberId? ReviewedByMemberId { get; private set; }

    public DateTimeOffset? ReviewedAt { get; private set; }

    public string? ReviewNote { get; private set; }

    public static CorrectionRequest Open(AttendanceSessionId sessionId, MemberId requester, AttendanceStatus current, AttendanceStatus requested, string reason) => new()
    {
        Id = CorrectionRequestId.New(),
        AttendanceSessionId = sessionId,
        RequesterMemberId = requester,
        CurrentStatus = current,
        RequestedStatus = requested,
        Reason = Guard.AgainstNullOrWhiteSpace(reason),
        State = CorrectionState.Pending,
    };

    public void Approve(MemberId reviewedBy, DateTimeOffset reviewedAt, string? note)
    {
        State = CorrectionState.Approved;
        ReviewedByMemberId = reviewedBy;
        ReviewedAt = reviewedAt;
        ReviewNote = note;
    }

    public void Reject(MemberId reviewedBy, DateTimeOffset reviewedAt, string? note)
    {
        State = CorrectionState.Rejected;
        ReviewedByMemberId = reviewedBy;
        ReviewedAt = reviewedAt;
        ReviewNote = note;
    }

    public void Withdraw() => State = CorrectionState.Withdrawn;
}
