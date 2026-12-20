using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Realtime;

public sealed record IssueMediaTokenCommand(
    RoomId RoomId,
    bool? LinkAllowMicrophone = null,
    bool? LinkAllowCamera = null,
    bool? LinkAllowScreenShare = null) : ICommand<MediaTokenDto>, IRequirePermission
{
    public string Permission => Permissions.RealtimeConnect;
}
