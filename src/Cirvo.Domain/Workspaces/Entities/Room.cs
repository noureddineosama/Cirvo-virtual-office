using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Workspaces.Entities;

public sealed class Room : TenantAggregate<RoomId>
{
    private Room()
    {
    }

    public Workspace? Workspace { get; private set; }

    public RoomAccessRule? AccessRule { get; private set; }

    public WorkspaceId WorkspaceId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public RoomType Type { get; private set; }

    public int? Capacity { get; private set; }

    /// <summary>Polygon on the logical grid (jsonb). Drawn on the map after the room is created.</summary>
    public string BoundaryJson { get; private set; } = "[]";

    public int SortOrder { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Room Create(WorkspaceId workspaceId, string name, RoomType type, int? capacity) => new()
    {
        Id = RoomId.New(),
        WorkspaceId = workspaceId,
        Name = Guard.AgainstNullOrWhiteSpace(name),
        Type = type,
        Capacity = capacity,
    };

    public void Update(string name, RoomType type, int? capacity, string? boundaryJson, int? sortOrder)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name);
        Type = type;
        Capacity = capacity;
        if (!string.IsNullOrWhiteSpace(boundaryJson))
        {
            BoundaryJson = boundaryJson;
        }

        if (sortOrder is { } order)
        {
            SortOrder = order;
        }
    }

    public void Archive(DateTimeOffset now) => ArchivedAt ??= now;
}
