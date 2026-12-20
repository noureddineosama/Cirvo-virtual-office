using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Organization;

internal sealed class UpdateOrganizationCommandHandler(
    ITenancyStore tenancyStore,
    IAuditTrail auditTrail) : ICommandHandler<UpdateOrganizationCommand, OrganizationDetailsDto>
{
    public async Task<Result<OrganizationDetailsDto>> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var org = await tenancyStore.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        if (!org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot modify settings in its current state.");
        }

        org.UpdateProfile(request.Name, request.TimeZoneId, request.Language, request.WeekStartsOn);
        var policy = await tenancyStore.GetOrganizationPolicyAsync(cancellationToken);
        policy?.Update(
            request.GuestApproval,
            request.RecordingsAllowed,
            request.MentorsMayRecord,
            sessionTimeoutMinutes: request.SessionTimeoutMinutes,
            recordingRetentionDays: request.RecordingRetentionDays);

        auditTrail.Record(AuditCategory.Policy, "organization.settings_updated", "Organization", org.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);

        return new OrganizationDetailsDto(
            org.Id.Value,
            org.Name,
            org.Slug,
            org.Status.ToString(),
            org.TimeZoneId,
            org.Language,
            org.WeekStartsOn.ToString(),
            org.TrialEndsAt,
            (policy?.GuestApproval ?? GuestApprovalMode.Required).ToString(),
            policy?.RecordingsAllowed ?? false,
            policy?.MentorsMayRecord ?? false,
            policy?.SessionTimeoutMinutes ?? 30,
            policy?.RecordingRetentionDays ?? 90);
    }
}
