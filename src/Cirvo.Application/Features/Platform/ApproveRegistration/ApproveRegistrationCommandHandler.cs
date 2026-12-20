using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class ApproveRegistrationCommandHandler(
    IPlatformStore platformStore,
    IAuthStore authStore,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<ApproveRegistrationCommand, ApprovedRegistrationDto>
{
    public async Task<Result<ApprovedRegistrationDto>> Handle(ApproveRegistrationCommand request, CancellationToken cancellationToken)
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

        // Security rule: the applicant cannot approve their own registration request.
        var reviewer = await authStore.FindUserByIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (reviewer is not null && string.Equals(reviewer.PhoneE164, registration.PhoneE164, StringComparison.Ordinal))
        {
            return Error.Forbidden(ErrorCodes.Platform.SelfApprovalForbidden, "Applicant cannot approve their own request.");
        }

        var now = clock.GetUtcNow();
        var (org, adminUser) = await platformStore.ProvisionApprovedOrganizationAsync(registration, currentUser.UserId!.Value, now, cancellationToken);
        return new ApprovedRegistrationDto(registration.Id.Value, org.Id.Value, adminUser.Id.Value, org.TrialEndsAt!.Value);
    }
}
