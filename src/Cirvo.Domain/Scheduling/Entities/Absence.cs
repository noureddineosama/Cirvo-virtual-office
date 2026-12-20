using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Scheduling.Entities;

/// <summary>Approved leave: generates an Excused expectation instead of Absent.</summary>
public sealed class Absence : TenantEntity<AbsenceId>
{
    private Absence()
    {
    }

    public MemberId MemberId { get; private set; }

    public DateOnly FromDate { get; private set; }

    public DateOnly ToDate { get; private set; }

    public string? Reason { get; private set; }

    public AbsenceStatus Status { get; private set; }

    public MemberId? DecidedByMemberId { get; private set; }

    public static Absence Request(MemberId memberId, DateOnly from, DateOnly to, string? reason) => new()
    {
        Id = AbsenceId.New(),
        MemberId = memberId,
        FromDate = from,
        ToDate = to >= from ? to : throw new ArgumentException("The absence cannot end before it starts.", nameof(to)),
        Reason = reason,
        Status = AbsenceStatus.Pending,
    };

    public void Approve(MemberId decidedBy)
    {
        Status = AbsenceStatus.Approved;
        DecidedByMemberId = decidedBy;
    }

    public void Reject(MemberId decidedBy)
    {
        Status = AbsenceStatus.Rejected;
        DecidedByMemberId = decidedBy;
    }
}
