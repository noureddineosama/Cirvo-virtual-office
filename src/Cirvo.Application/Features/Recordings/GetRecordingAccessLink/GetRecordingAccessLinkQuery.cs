using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record GetRecordingAccessLinkQuery(RecordingId RecordingId)
    : IQuery<RecordingAccessLinkDto>, IRequirePermission
{
    public string Permission => Permissions.RecordingsView;
}
