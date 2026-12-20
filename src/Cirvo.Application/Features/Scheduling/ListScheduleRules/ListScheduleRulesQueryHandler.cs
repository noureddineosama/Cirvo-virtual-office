using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class ListScheduleRulesQueryHandler(ISchedulingStore store, ICurrentUser currentUser)
    : IQueryHandler<ListScheduleRulesQuery, IReadOnlyList<ScheduleRuleDto>>
{
    public async Task<Result<IReadOnlyList<ScheduleRuleDto>>> Handle(ListScheduleRulesQuery request, CancellationToken cancellationToken)
    {
        var rules = await store.ListRulesAsync(cancellationToken);

        if (!currentUser.HasPermission(Permissions.SchedulesManage) && currentUser.UserId is { } userId)
        {
            var member = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (member is null)
            {
                return Array.Empty<ScheduleRuleDto>();
            }

            var myTeams = (await store.GetMemberTeamIdsAsync(member.Id, cancellationToken))
                .Concat(await store.GetMentorTeamIdsAsync(member.Id, cancellationToken))
                .ToHashSet();

            rules = rules.Where(r =>
                r.Audience == ScheduleAudience.Everyone ||
                (r.TeamId is { } tid && myTeams.Contains(tid)) ||
                r.Members.Any(m => m.MemberId == member.Id)).ToList();
        }

        var result = rules.Select(r => new ScheduleRuleDto(
            r.Id.Value,
            r.Name,
            r.Kind,
            r.Audience,
            r.TeamId?.Value,
            r.WorkspaceId?.Value,
            r.RoomId?.Value,
            r.CurrentVersionId?.Value,
            r.EndedAt,
            r.Versions.OrderByDescending(v => v.VersionNumber).Select(v => new ScheduleRuleVersionDto(
                v.Id.Value,
                v.VersionNumber,
                v.EffectiveFrom,
                v.Days,
                v.StartLocalTime,
                v.EndLocalTime,
                v.TimeZoneId,
                v.GraceMinutes,
                v.CountsTowardAttendance)).ToList())).ToList();

        return result;
    }
}
