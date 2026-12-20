using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Realtime;

public sealed record CreateRealtimeTicketCommand(WorkspaceId WorkspaceId)
    : ICommand<RealtimeTicketDto>, IRequirePermission
{
    public string Permission => Permissions.RealtimeConnect;
}
