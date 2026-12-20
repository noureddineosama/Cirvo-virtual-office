using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Organization;

internal sealed class GetOrganizationQueryHandler(ITenancyStore tenancyStore)
    : IQueryHandler<GetOrganizationQuery, OrganizationDetailsDto>
{
    public async Task<Result<OrganizationDetailsDto>> Handle(GetOrganizationQuery request, CancellationToken cancellationToken)
    {
        var org = await tenancyStore.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        var policy = await tenancyStore.GetOrganizationPolicyAsync(cancellationToken);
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
