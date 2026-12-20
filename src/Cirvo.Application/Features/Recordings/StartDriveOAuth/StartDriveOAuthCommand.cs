using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Recordings;

public sealed record StartDriveOAuthCommand(string RedirectUri)
    : ICommand<DriveOAuthStartDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
