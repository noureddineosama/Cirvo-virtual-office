using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record StopRecordingCommand(
    RecordingId RecordingId,
    string? TempObjectKey = null,
    long? SizeBytes = null) : ICommand<RecordingDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsStart;
}
