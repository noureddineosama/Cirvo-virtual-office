using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Profile;

internal sealed class GetMeQueryHandler(
    ITenancyStore tenancyStore,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    TimeProvider clock) : IQueryHandler<GetMeQuery, MeBootstrapDto>
{
    public async Task<Result<MeBootstrapDto>> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var user = await tenancyStore.FindUserByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "User not found.");
        }

        MeOrganizationDto? orgDto = null;
        string? roleCode = null;
        IReadOnlyDictionary<string, bool> flags = new Dictionary<string, bool>();

        if (tenantContext.IsResolved)
        {
            var org = await tenancyStore.GetCurrentOrganizationAsync(cancellationToken);
            var policy = await tenancyStore.GetOrganizationPolicyAsync(cancellationToken);
            var attendance = await tenancyStore.GetLatestAttendancePolicyAsync(cancellationToken);
            var member = await tenancyStore.GetMemberByUserIdAsync(userId, cancellationToken);
            if (member is not null)
            {
                var role = await tenancyStore.FindRoleByIdAsync(member.RoleId, cancellationToken);
                roleCode = role?.Code;
            }

            flags = await tenancyStore.GetTenantFeatureFlagsAsync(cancellationToken);
            if (org is not null)
            {
                orgDto = new MeOrganizationDto(
                    org.Id.Value,
                    org.Name,
                    org.Slug,
                    org.Status.ToString(),
                    org.TimeZoneId,
                    org.Language,
                    org.WeekStartsOn.ToString(),
                    org.TrialEndsAt,
                    policy?.SessionTimeoutMinutes ?? 30,
                    attendance?.GraceMinutes ?? 10,
                    attendance?.HeartbeatSeconds ?? 30,
                    attendance?.MinAttendancePercent ?? 80);
            }
        }

        return new MeBootstrapDto(
            user.Id.Value,
            user.FullName,
            user.PhoneE164,
            user.PreferredLanguage,
            orgDto,
            roleCode,
            currentUser.Permissions.OrderBy(p => p, StringComparer.Ordinal).ToList(),
            flags,
            clock.GetUtcNow());
    }
}
