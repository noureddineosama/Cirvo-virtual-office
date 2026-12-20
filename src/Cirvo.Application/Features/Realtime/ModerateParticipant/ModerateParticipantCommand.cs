using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Realtime;

public sealed record ModerateParticipantCommand(
    RoomId RoomId,
    Guid TargetParticipantId,
    ModerationAction Action,
    string? Reason = null) : ICommand, IRequirePermission
{
    public string Permission => Permissions.MediaModerate;
}
