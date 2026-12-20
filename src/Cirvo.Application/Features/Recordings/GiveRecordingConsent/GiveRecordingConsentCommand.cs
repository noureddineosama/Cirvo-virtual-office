using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Recordings;

public sealed record GiveRecordingConsentCommand(
    RecordingId RecordingId,
    string NoticeVersion,
    GuestIdentityId? GuestIdentityId = null) : ICommand<Guid>, IRequirePermission
{
    public string Permission => Permissions.RealtimeConnect;
}
