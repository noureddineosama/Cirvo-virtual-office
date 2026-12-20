using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record DeleteRecordingCommand(RecordingId RecordingId)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
