using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

/// <summary>Role-scoped recording list: OrgAdmin = all, Mentor = hosted + cohort, Student = own cohort.</summary>
internal sealed class ListRecordingsQueryHandler(
    IRecordingStore store,
    ICurrentUser currentUser) : IQueryHandler<ListRecordingsQuery, IReadOnlyList<RecordingDto>>
{
    public async Task<Result<IReadOnlyList<RecordingDto>>> Handle(ListRecordingsQuery request, CancellationToken cancellationToken)
    {
        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var role = await store.GetMemberRoleCodeAsync(member, cancellationToken);
        var limit = Math.Clamp(request.Limit, 1, 200);
        var all = await store.ListRecordingsAsync(request.TeamId, limit, cancellationToken);

        IEnumerable<Domain.Recordings.Entities.Recording> visible = all.Where(r => r.Status != RecordingStatus.Deleted);

        if (string.Equals(role, "SeniorMentor", StringComparison.Ordinal))
        {
            var cohortTeams = await store.GetMentorTeamIdsAsync(member.Id, cancellationToken);
            visible = visible.Where(r =>
                r.StartedByMemberId == member.Id
                || (r.TeamId is { } tid && cohortTeams.Contains(tid)));
        }
        else if (string.Equals(role, "Student", StringComparison.Ordinal))
        {
            var memberTeams = await store.GetMemberTeamIdsAsync(member.Id, cancellationToken);
            visible = visible.Where(r => r.TeamId is { } tid && memberTeams.Contains(tid));
        }

        return visible.Select(RecordingMapper.ToDto).ToList();
    }
}
