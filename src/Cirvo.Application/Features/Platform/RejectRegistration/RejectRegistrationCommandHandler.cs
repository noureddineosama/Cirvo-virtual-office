using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class RejectRegistrationCommandHandler(
    IPlatformStore platformStore,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<RejectRegistrationCommand>
{
    public async Task<Result> Handle(RejectRegistrationCommand request, CancellationToken cancellationToken)
    {
        var registration = await platformStore.FindRegistrationByIdAsync(request.RegistrationId, cancellationToken);
        if (registration is null)
        {
            return Error.NotFound(ErrorCodes.Platform.RegistrationNotFound, "Registration request not found.");
        }

        if (registration.Status != RegistrationStatus.Pending)
        {
            return Error.Conflict(ErrorCodes.Platform.RegistrationAlreadyReviewed, "Registration request was already reviewed.");
        }

        registration.Reject(currentUser.UserId!.Value, request.Reason.Trim(), clock.GetUtcNow());
        await platformStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
