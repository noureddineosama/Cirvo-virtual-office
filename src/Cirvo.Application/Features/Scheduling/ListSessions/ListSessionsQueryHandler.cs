using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class ListSessionsQueryHandler(ISchedulingStore store, ICurrentUser currentUser)
    : IQueryHandler<ListSessionsQuery, IReadOnlyList<ScheduledSessionDto>>
{
    public async Task<Result<IReadOnlyList<ScheduledSessionDto>>> Handle(ListSessionsQuery request, CancellationToken cancellationToken)
    {
        var sessions = await store.ListSessionsAsync(request.FromUtc, request.ToUtc, request.TeamId, request.IncludeOptional, cancellationToken);

        if (!currentUser.HasPermission(Permissions.SchedulesManage) && currentUser.UserId is { } userId)
        {
            var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (member is null)
            {
                return Array.Empty<ScheduledSessionDto>();
            }

            var allowedTeams = (await store.GetMemberTeamIdsAsync(member.Id, cancellationToken))
                .Concat(await store.GetMentorTeamIdsAsync(member.Id, cancellationToken))
                .ToHashSet();

            sessions = sessions.Where(s => s.TeamId is null || allowedTeams.Contains(s.TeamId.Value)).ToList();
        }

        return sessions.Select(SchedulingHelpers.ToDto).ToList();
    }
}
