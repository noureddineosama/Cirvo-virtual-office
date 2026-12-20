using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class RetryRecordingUploadCommandHandler(
    IRecordingStore store,
    IBackgroundJobs backgroundJobs,
    ICurrentUser currentUser,
    IClientRequestContext clientContext,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<RetryRecordingUploadCommand, RecordingDto>
{
    public async Task<Result<RecordingDto>> Handle(RetryRecordingUploadCommand request, CancellationToken cancellationToken)
    {
        var recording = await store.FindRecordingByIdAsync(request.RecordingId, cancellationToken);
        if (recording is null)
        {
            return Error.NotFound(ErrorCodes.Recording.NotFound, "Recording not found.");
        }

        if (!recording.CanManualRetry)
        {
            return Error.Conflict(ErrorCodes.Recording.InvalidState, "Only failed recordings can be manually retried.");
        }

        var drive = await store.GetDriveConnectionAsync(cancellationToken);
        if (drive is null || !drive.IsUsable)
        {
            return Error.Conflict(ErrorCodes.Recording.DriveDisconnected, "Google Drive must be connected before retrying.");
        }

        recording.RequestManualRetry();

        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is not null)
        {
            var log = recording.RecordAccess(member.Id, RecordingAccessAction.Retry, clientContext.IpAddress, clock.GetUtcNow());
            store.AddAccessLog(log);
        }

        auditTrail.Record(AuditCategory.Recording, "recording.upload_retried", "Recording", recording.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);

        backgroundJobs.Enqueue<IRecordingUploadProcessor>(p => p.ProcessAsync(recording.Id, CancellationToken.None));
        return RecordingMapper.ToDto(recording);
    }
}
