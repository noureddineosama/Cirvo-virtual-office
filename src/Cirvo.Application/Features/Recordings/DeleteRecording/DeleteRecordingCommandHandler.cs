using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Recordings;

internal sealed class DeleteRecordingCommandHandler(
    IRecordingStore store,
    ITempRecordingStorage tempStorage,
    IGoogleOAuthService oauthService,
    IGoogleDriveClient driveClient,
    IDriveTokenProtector protector,
    ICurrentUser currentUser,
    IClientRequestContext clientContext,
    IAuditTrail auditTrail,
    TimeProvider clock,
    ILogger<DeleteRecordingCommandHandler> logger) : ICommandHandler<DeleteRecordingCommand>
{
    public async Task<Result> Handle(DeleteRecordingCommand request, CancellationToken cancellationToken)
    {
        var recording = await store.FindRecordingByIdAsync(request.RecordingId, cancellationToken);
        if (recording is null || recording.Status == RecordingStatus.Deleted)
        {
            return Error.NotFound(ErrorCodes.Recording.NotFound, "Recording not found.");
        }

        if (!string.IsNullOrWhiteSpace(recording.TempObjectKey))
        {
            await tempStorage.DeleteAsync(recording.TempObjectKey, cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(recording.DriveFileId))
        {
            var drive = await store.GetDriveConnectionAsync(cancellationToken);
            if (drive is { IsUsable: true })
            {
                try
                {
                    var refreshToken = protector.Unprotect(drive.RefreshTokenEncrypted!);
                    var accessToken = await oauthService.RefreshAccessTokenAsync(refreshToken, cancellationToken);
                    await driveClient.DeleteFileAsync(accessToken, recording.DriveFileId, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogWarning(ex, "Best-effort Drive file deletion failed for recording {RecordingId}", recording.Id.Value);
                }
            }
        }

        var now = clock.GetUtcNow();
        var member = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (member is not null)
        {
            var log = recording.RecordAccess(member.Id, RecordingAccessAction.Delete, clientContext.IpAddress, now);
            store.AddAccessLog(log);
        }

        recording.MarkDeleted(now);
        auditTrail.Record(AuditCategory.Recording, "recording.deleted", "Recording", recording.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
