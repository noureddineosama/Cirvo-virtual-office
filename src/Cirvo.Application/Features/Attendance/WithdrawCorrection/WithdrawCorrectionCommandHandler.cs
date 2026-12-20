using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class WithdrawCorrectionCommandHandler(IAttendanceStore store, ICurrentUser currentUser)
    : ICommandHandler<WithdrawCorrectionCommand>
{
    public async Task<Result> Handle(WithdrawCorrectionCommand request, CancellationToken cancellationToken)
    {
        var correction = await store.FindCorrectionRequestByIdAsync(request.CorrectionRequestId, cancellationToken);
        if (correction is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.CorrectionNotFound, "Correction request not found.");
        }

        if (correction.State != CorrectionState.Pending)
        {
            return Error.Conflict(ErrorCodes.Attendance.CorrectionAlreadyDecided, "Correction request has already been decided.");
        }

        if (currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "Sign in required.");
        }

        var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
        if (caller is null || caller.Id != correction.RequesterMemberId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Only the requester can withdraw a correction request.");
        }

        correction.Withdraw();
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
