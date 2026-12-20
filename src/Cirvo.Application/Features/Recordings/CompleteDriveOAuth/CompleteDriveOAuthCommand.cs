using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Application.Features.Recordings;

public sealed record CompleteDriveOAuthCommand(string Code, string State)
    : ICommand<DriveConnectionDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
