using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Features.Realtime;

public sealed record GetWorkspacePresenceQuery(WorkspaceId WorkspaceId)
    : IQuery<WorkspacePresenceDto>, IRequirePermission
{
    public string Permission => Permissions.WorkspacesView;
}
