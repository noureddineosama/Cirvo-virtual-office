using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record UpdateRoomCommand(
    WorkspaceId WorkspaceId,
    RoomId RoomId,
    string Name,
    RoomType Type,
    int? Capacity,
    string? BoundaryJson,
    int? SortOrder,
    RoomVisibility Visibility,
    bool GuestsAllowed,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool RecordingAllowed) : ICommand, IRequirePermission
{
    public string Permission => Permissions.WorkspacesManage;
}
