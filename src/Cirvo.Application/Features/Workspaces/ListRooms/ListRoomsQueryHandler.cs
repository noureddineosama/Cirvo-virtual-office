using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class ListRoomsQueryHandler(IWorkspaceStore store)
    : IQueryHandler<ListRoomsQuery, IReadOnlyList<RoomDto>>
{
    public async Task<Result<IReadOnlyList<RoomDto>>> Handle(ListRoomsQuery request, CancellationToken cancellationToken)
    {
        var workspace = await store.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        var rooms = await store.ListRoomsAsync(request.WorkspaceId, cancellationToken);
        return rooms
            .Where(r => r.ArchivedAt is null)
            .OrderBy(r => r.SortOrder)
            .Select(r => new RoomDto(
                r.Id.Value,
                r.WorkspaceId.Value,
                r.Name,
                r.Type.ToString(),
                r.Capacity,
                r.BoundaryJson,
                r.SortOrder,
                (r.AccessRule?.Visibility ?? RoomVisibility.MembersOnly).ToString(),
                r.AccessRule?.GuestsAllowed ?? false,
                r.AccessRule?.AllowMicrophone ?? true,
                r.AccessRule?.AllowCamera ?? true,
                r.AccessRule?.AllowScreenShare ?? true,
                r.AccessRule?.RecordingAllowed ?? false))
            .ToList();
    }
}
