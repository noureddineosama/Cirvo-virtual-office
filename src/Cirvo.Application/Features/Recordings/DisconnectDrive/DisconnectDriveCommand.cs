using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Recordings;

public sealed record DisconnectDriveCommand : ICommand<DriveConnectionDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
