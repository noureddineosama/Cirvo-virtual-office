using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class GetTeamCalendarQueryHandler(ISchedulingStore store, ICurrentUser currentUser)
    : IQueryHandler<GetTeamCalendarQuery, IReadOnlyList<ScheduledSessionDto>>
{
    public async Task<Result<IReadOnlyList<ScheduledSessionDto>>> Handle(GetTeamCalendarQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.HasPermission(Permissions.SchedulesManage) && currentUser.UserId is { } userId)
        {
            var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (member is null)
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You cannot view this team calendar.");
            }

            var allowedTeams = (await store.GetMemberTeamIdsAsync(member.Id, cancellationToken))
                .Concat(await store.GetMentorTeamIdsAsync(member.Id, cancellationToken))
                .ToHashSet();

            if (!allowedTeams.Contains(request.TeamId))
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You cannot view this team calendar.");
            }
        }

        var sessions = await store.ListSessionsAsync(request.FromUtc, request.ToUtc, request.TeamId, includeOptional: true, cancellationToken);
        return sessions.Select(SchedulingHelpers.ToDto).ToList();
    }
}
