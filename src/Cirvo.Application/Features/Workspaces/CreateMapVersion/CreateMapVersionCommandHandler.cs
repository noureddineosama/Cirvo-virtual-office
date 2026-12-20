using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class CreateMapVersionCommandHandler(IWorkspaceStore store)
    : ICommandHandler<CreateMapVersionCommand, MapVersionDto>
{
    public async Task<Result<MapVersionDto>> Handle(CreateMapVersionCommand request, CancellationToken cancellationToken)
    {
        var org = await store.GetCurrentOrganizationAsync(cancellationToken);
        if (org is null || !org.CanCreateContent)
        {
            return Error.Forbidden(ErrorCodes.Organization.CannotCreateContent, "Organization cannot create content.");
        }

        var workspace = await store.FindWorkspaceByIdAsync(request.WorkspaceId, cancellationToken);
        if (workspace is null)
        {
            return Error.NotFound(ErrorCodes.Workspace.NotFound, "Workspace not found.");
        }

        if (!IsValidMapSchema(request.DataJson))
        {
            return Error.Validation(ErrorCodes.Workspace.MapSchemaInvalid, "Map JSON must be a valid object with a tiles array.");
        }

        var version = await store.GetNextMapVersionNumberAsync(workspace.Id, cancellationToken);
        var map = MapVersion.Draft(workspace.Id, version, request.GridWidth, request.GridHeight, request.DataJson);
        store.AddMapVersion(map);
        await store.SaveChangesAsync(cancellationToken);

        return new MapVersionDto(map.Id.Value, map.WorkspaceId.Value, map.VersionNumber, map.SchemaVersion, map.GridWidth, map.GridHeight, map.PublishedAt);
    }

    private static bool IsValidMapSchema(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("tiles", out var tiles)
                && tiles.ValueKind == JsonValueKind.Array;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
