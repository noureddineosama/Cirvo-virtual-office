using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record CreateAccessLinkCommand(
    AccessLinkType Type,
    WorkspaceId? WorkspaceId,
    RoomId? RoomId,
    int ExpiresInMinutes,
    int? MaxUses,
    bool HostApprovalRequired,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool AllowChat,
    UserId? BoundUserId = null,
    string? BoundPhoneE164 = null) : ICommand<CreatedAccessLinkDto>, IRequirePermission
{
    public string Permission => Permissions.AccessLinksCreate;
}
