using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record StartRecordingCommand(
    RoomId RoomId,
    ScheduledSessionId? ScheduledSessionId = null,
    TeamId? TeamId = null) : ICommand<RecordingDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsStart;
}
