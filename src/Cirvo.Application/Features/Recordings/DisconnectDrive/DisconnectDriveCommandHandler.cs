using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class DisconnectDriveCommandHandler(
    IRecordingStore store,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<DisconnectDriveCommand, DriveConnectionDto>
{
    public async Task<Result<DriveConnectionDto>> Handle(DisconnectDriveCommand request, CancellationToken cancellationToken)
    {
        var connection = await store.GetDriveConnectionAsync(cancellationToken);
        if (connection is null)
        {
            return new DriveConnectionDto(DriveConnectionStatus.NotConnected.ToString(), null, null, null, null, null, null);
        }

        connection.Disconnect(clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Recording, "recording.drive_disconnected", "DriveConnection", connection.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);

        return new DriveConnectionDto(
            connection.Status.ToString(),
            connection.AccountEmail,
            connection.FolderPath,
            connection.Scopes,
            connection.ConnectedAt,
            connection.LastCheckedAt,
            connection.ErrorCode);
    }
}
