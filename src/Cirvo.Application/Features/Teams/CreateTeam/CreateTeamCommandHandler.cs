using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Teams;

internal sealed class CreateTeamCommandHandler(ITenancyStore tenancyStore, IAuditTrail auditTrail)
    : ICommandHandler<CreateTeamCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var org = await tenancyStore.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create content.");
        }

        var team = Team.Create(request.Name.Trim(), request.Description?.Trim());
        tenancyStore.AddTeam(team);
        auditTrail.Record(AuditCategory.Membership, "team.created", "Team", team.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);
        return team.Id.Value;
    }
}
