using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class RequestAbsenceCommandHandler(ISchedulingStore store, ICurrentUser currentUser)
    : ICommandHandler<RequestAbsenceCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RequestAbsenceCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (caller is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var targetMemberId = request.MemberId ?? caller.Id;
        if (targetMemberId != caller.Id && !currentUser.HasPermission(Permissions.SchedulesManage))
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You can only request absence for yourself.");
        }

        var absence = Absence.Request(targetMemberId, request.FromDate, request.ToDate, request.Reason);
        store.AddAbsence(absence);
        await store.SaveChangesAsync(cancellationToken);
        return absence.Id.Value;
    }
}
