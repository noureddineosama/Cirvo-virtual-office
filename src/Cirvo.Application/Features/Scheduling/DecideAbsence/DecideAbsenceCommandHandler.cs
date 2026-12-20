using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class DecideAbsenceCommandHandler(ISchedulingStore store, ICurrentUser currentUser, IAuditTrail audit)
    : ICommandHandler<DecideAbsenceCommand>
{
    public async Task<Result> Handle(DecideAbsenceCommand request, CancellationToken cancellationToken)
    {
        var absence = await store.FindAbsenceByIdAsync(request.AbsenceId, cancellationToken);
        if (absence is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.AbsenceNotFound, "Absence request not found.");
        }

        if (absence.Status != AbsenceStatus.Pending)
        {
            return Error.Conflict(ErrorCodes.Scheduling.AbsenceAlreadyDecided, "Absence request has already been decided.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var reviewer = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (reviewer is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        if (request.Approve)
        {
            absence.Approve(reviewer.Id);
        }
        else
        {
            absence.Reject(reviewer.Id);
        }

        audit.Record(AuditCategory.Schedule, request.Approve ? "absence.approved" : "absence.rejected", "Absence", absence.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
