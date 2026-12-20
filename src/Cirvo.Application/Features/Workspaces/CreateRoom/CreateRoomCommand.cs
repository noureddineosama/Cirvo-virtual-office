using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record CreateRoomCommand(
    WorkspaceId WorkspaceId,
    string Name,
    RoomType Type,
    int? Capacity,
    RoomVisibility Visibility,
    bool GuestsAllowed,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool RecordingAllowed) : ICommand<Guid>, IRequirePermission
{
    public string Permission => Permissions.WorkspacesManage;
}
