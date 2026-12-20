using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>Immutable published map. The authoritative 2D logical grid; camera rotation/zoom is client-only (ADR-004).</summary>
public sealed class MapVersion : TenantEntity<MapVersionId>
{
    private MapVersion()
    {
    }

    public Workspace? Workspace { get; private set; }

    public WorkspaceId WorkspaceId { get; private set; }

    public int VersionNumber { get; private set; }

    public int SchemaVersion { get; private set; } = 1;

    public int GridWidth { get; private set; }

    public int GridHeight { get; private set; }

    /// <summary>Tiles, objects and collision (jsonb), validated against the map JSON schema.</summary>
    public string DataJson { get; private set; } = "{}";

    public DateTimeOffset? PublishedAt { get; private set; }

    public MemberId? PublishedByMemberId { get; private set; }

    public static MapVersion Draft(WorkspaceId workspaceId, int versionNumber, int gridWidth, int gridHeight, string dataJson) => new()
    {
        Id = MapVersionId.New(),
        WorkspaceId = workspaceId,
        VersionNumber = Guard.AgainstOutOfRange(versionNumber, 1, int.MaxValue),
        GridWidth = Guard.AgainstOutOfRange(gridWidth, 1, 10_000),
        GridHeight = Guard.AgainstOutOfRange(gridHeight, 1, 10_000),
        DataJson = dataJson,
    };

    public void Publish(MemberId publishedBy, DateTimeOffset now)
    {
        PublishedAt ??= now;
        PublishedByMemberId ??= publishedBy;
    }
}
