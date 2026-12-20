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

internal sealed class AssignTeamMentorCommandHandler(ITenancyStore tenancyStore, IAuditTrail auditTrail, TimeProvider clock)
    : ICommandHandler<AssignTeamMentorCommand>
{
    public async Task<Result> Handle(AssignTeamMentorCommand request, CancellationToken cancellationToken)
    {
        var team = await tenancyStore.FindTeamByIdAsync(request.TeamId, cancellationToken);
        if (team is null)
        {
            return Error.NotFound(ErrorCodes.Organization.TeamNotFound, "Team not found.");
        }

        var mentor = await tenancyStore.FindMemberByIdAsync(request.MentorMemberId, cancellationToken);
        if (mentor is null)
        {
            return Error.NotFound(ErrorCodes.Auth.MemberNotFound, "Member not found.");
        }

        var now = clock.GetUtcNow();
        var current = await tenancyStore.GetActiveMentorAssignmentAsync(request.TeamId, cancellationToken);
        if (current is not null)
        {
            current.Unassign(now);
        }

        tenancyStore.AddMentorAssignment(MentorAssignment.Assign(request.TeamId, request.MentorMemberId, now));
        auditTrail.Record(AuditCategory.Membership, "team.mentor_assigned", "Team", team.Id.Value.ToString(), reason: mentor.Id.Value.ToString());
        await tenancyStore.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
