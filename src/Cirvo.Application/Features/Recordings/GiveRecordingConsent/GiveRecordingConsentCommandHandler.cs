using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class GiveRecordingConsentCommandHandler(
    IRecordingStore store,
    ICurrentUser currentUser,
    IClientRequestContext clientContext,
    TimeProvider clock) : ICommandHandler<GiveRecordingConsentCommand, Guid>
{
    public async Task<Result<Guid>> Handle(GiveRecordingConsentCommand request, CancellationToken cancellationToken)
    {
        var recording = await store.FindRecordingByIdAsync(request.RecordingId, cancellationToken);
        if (recording is null)
        {
            return Error.NotFound(ErrorCodes.Recording.NotFound, "Recording not found.");
        }

        var member = currentUser.UserId is { } userId
            ? await store.GetMemberByUserIdAsync(userId, cancellationToken)
            : null;

        if (member is null && request.GuestIdentityId is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "A member or guest identity is required to record consent.");
        }

        var consent = recording.RecordConsent(
            member?.Id,
            request.GuestIdentityId,
            request.NoticeVersion.Trim(),
            clientContext.IpAddress,
            clock.GetUtcNow());

        store.AddConsent(consent);
        await store.SaveChangesAsync(cancellationToken);
        return consent.Id.Value;
    }
}
