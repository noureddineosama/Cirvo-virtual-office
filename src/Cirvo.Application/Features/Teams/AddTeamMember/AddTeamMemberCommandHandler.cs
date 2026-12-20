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

internal sealed class AddTeamMemberCommandHandler(ITenancyStore tenancyStore, TimeProvider clock)
    : ICommandHandler<AddTeamMemberCommand>
{
    public async Task<Result> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var team = await tenancyStore.FindTeamByIdAsync(request.TeamId, cancellationToken);
        if (team is null)
        {
            return Error.NotFound(ErrorCodes.Organization.TeamNotFound, "Team not found.");
        }

        var member = await tenancyStore.FindMemberByIdAsync(request.MemberId, cancellationToken);
        if (member is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var existing = await tenancyStore.FindActiveTeamMemberAsync(request.TeamId, request.MemberId, cancellationToken);
        if (existing is null)
        {
            tenancyStore.AddTeamMember(TeamMember.Join(request.TeamId, request.MemberId, clock.GetUtcNow()));
            await tenancyStore.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
