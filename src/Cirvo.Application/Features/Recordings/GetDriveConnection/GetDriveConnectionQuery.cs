using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Recordings;

public sealed record GetDriveConnectionQuery : IQuery<DriveConnectionDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
