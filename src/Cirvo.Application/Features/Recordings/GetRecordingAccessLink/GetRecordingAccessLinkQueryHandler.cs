using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

/// <summary>Permission-checked recording link access; every view is logged in <c>RecordingAccessLog</c> (links are never public).</summary>
internal sealed class GetRecordingAccessLinkQueryHandler(
    IRecordingStore store,
    ICurrentUser currentUser,
    IClientRequestContext clientContext,
    TimeProvider clock) : IQueryHandler<GetRecordingAccessLinkQuery, RecordingAccessLinkDto>
{
    public async Task<Result<RecordingAccessLinkDto>> Handle(GetRecordingAccessLinkQuery request, CancellationToken cancellationToken)
    {
        var recording = await store.FindRecordingByIdAsync(request.RecordingId, cancellationToken);
        if (recording is null || recording.Status == RecordingStatus.Deleted)
        {
            return Error.NotFound(ErrorCodes.Recording.NotFound, "Recording not found.");
        }

        if (recording.Status != RecordingStatus.Uploaded || string.IsNullOrWhiteSpace(recording.DriveWebLink))
        {
            return Error.Conflict(ErrorCodes.Recording.InvalidState, "Recording is not yet available in Google Drive.");
        }

        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var role = await store.GetMemberRoleCodeAsync(member, cancellationToken);
        if (string.Equals(role, "SeniorMentor", StringComparison.Ordinal))
        {
            var cohortTeams = await store.GetMentorTeamIdsAsync(member.Id, cancellationToken);
            var allowed = recording.StartedByMemberId == member.Id
                || (recording.TeamId is { } tid && cohortTeams.Contains(tid));
            if (!allowed)
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You do not have access to this recording.");
            }
        }
        else if (string.Equals(role, "Student", StringComparison.Ordinal))
        {
            var memberTeams = await store.GetMemberTeamIdsAsync(member.Id, cancellationToken);
            if (recording.TeamId is not { } tid || !memberTeams.Contains(tid))
            {
                return Error.Forbidden(ErrorCodes.Auth.Forbidden, "You do not have access to this recording.");
            }
        }

        var now = clock.GetUtcNow();
        var log = recording.RecordAccess(member.Id, RecordingAccessAction.Open, clientContext.IpAddress, now);
        store.AddAccessLog(log);
        await store.SaveChangesAsync(cancellationToken);

        return new RecordingAccessLinkDto(
            recording.Id.Value,
            recording.DriveWebLink,
            recording.FileName ?? $"{recording.Id.Value:N}.mp4",
            now);
    }
}
