using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class GetDriveConnectionQueryHandler(IRecordingStore store)
    : IQueryHandler<GetDriveConnectionQuery, DriveConnectionDto>
{
    public async Task<Result<DriveConnectionDto>> Handle(GetDriveConnectionQuery request, CancellationToken cancellationToken)
    {
        var drive = await store.GetDriveConnectionAsync(cancellationToken);
        if (drive is null)
        {
            return new DriveConnectionDto(DriveConnectionStatus.NotConnected.ToString(), null, null, null, null, null, null);
        }

        return new DriveConnectionDto(
            drive.Status.ToString(),
            drive.AccountEmail,
            drive.FolderPath,
            drive.Scopes,
            drive.ConnectedAt,
            drive.LastCheckedAt,
            drive.ErrorCode);
    }
}
