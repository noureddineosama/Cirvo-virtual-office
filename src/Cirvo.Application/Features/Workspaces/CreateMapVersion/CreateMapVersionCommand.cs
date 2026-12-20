using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

public sealed record CreateMapVersionCommand(
    WorkspaceId WorkspaceId,
    int GridWidth,
    int GridHeight,
    string DataJson) : ICommand<MapVersionDto>, IRequirePermission
{
    public string Permission => Permissions.WorkspacesManage;
}
