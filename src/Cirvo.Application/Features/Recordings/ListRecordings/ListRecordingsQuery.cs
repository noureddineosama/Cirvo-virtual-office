using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record ListRecordingsQuery(
    TeamId? TeamId = null,
    int Limit = 50) : IQuery<IReadOnlyList<RecordingDto>>, IRequirePermission
{
    public string Permission => Permissions.RecordingsView;
}
