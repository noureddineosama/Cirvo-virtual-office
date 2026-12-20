using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class GrantSupportAccessCommandHandler(
    IPlatformStore platformStore,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<GrantSupportAccessCommand, SupportAccessGrantDto>
{
    public async Task<Result<SupportAccessGrantDto>> Handle(GrantSupportAccessCommand request, CancellationToken cancellationToken)
    {
        var org = await platformStore.FindOrganizationByIdAsync(request.OrganizationId, cancellationToken);
        if (org is null)
        {
            return Error.NotFound(ErrorCodes.Organization.NotFound, "Organization not found.");
        }

        var grant = SupportAccessGrant.Open(
            currentUser.UserId!.Value,
            org.Id,
            request.Reason.Trim(),
            clock.GetUtcNow(),
            TimeSpan.FromMinutes(request.DurationMinutes));

        platformStore.AddSupportGrant(grant);
        await platformStore.SaveChangesAsync(cancellationToken);
        return new SupportAccessGrantDto(grant.Id.Value, grant.OrganizationId.Value, grant.Reason, grant.StartsAt, grant.ExpiresAt);
    }
}
