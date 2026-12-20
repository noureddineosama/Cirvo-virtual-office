using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Workspaces.Entities;

public sealed class Workspace : TenantAggregate<WorkspaceId>
{
    private Workspace()
    {
    }

    private readonly List<Room> _rooms = [];

    public IReadOnlyCollection<Room> Rooms => _rooms;

    private readonly List<MapVersion> _mapVersions = [];

    public IReadOnlyCollection<MapVersion> MapVersions => _mapVersions;

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public bool IsDefault { get; private set; }

    public MapVersionId? CurrentMapVersionId { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Workspace Create(string name, string slug, bool isDefault) => new()
    {
        Id = WorkspaceId.New(),
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Slug = Guard.AgainstNullOrWhiteSpace(slug),
        IsDefault = isDefault,
    };

    public void Update(string name) => Name = Guard.AgainstNullOrWhiteSpace(name);

    public void SetCurrentMapVersion(MapVersionId mapVersionId) => CurrentMapVersionId = mapVersionId;

    public void Archive(DateTimeOffset now) => ArchivedAt ??= now;
}
