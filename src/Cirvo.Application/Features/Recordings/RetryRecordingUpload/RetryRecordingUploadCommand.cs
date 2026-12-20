using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record RetryRecordingUploadCommand(RecordingId RecordingId)
    : ICommand<RecordingDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsManage;
}
