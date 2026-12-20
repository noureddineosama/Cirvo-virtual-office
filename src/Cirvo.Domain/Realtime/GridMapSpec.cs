namespace Cirvo.Domain.Realtime;

/// <summary>Immutable logical map specification used by the authoritative World Server for collision and room checks.</summary>
public sealed class GridMapSpec(
    int width,
    int height,
    IReadOnlySet<GridPosition> blockedTiles,
    IReadOnlyList<RoomBounds> rooms,
    double maxTilesPerSecond = 8.0,
    double proximityRadius = 3.0)
{
    public int Width { get; } = Math.Max(1, width);

    public int Height { get; } = Math.Max(1, height);

    public IReadOnlySet<GridPosition> BlockedTiles { get; } = blockedTiles;

    public IReadOnlyList<RoomBounds> Rooms { get; } = rooms;

    public double MaxTilesPerSecond { get; } = Math.Max(1.0, maxTilesPerSecond);

    public double ProximityRadius { get; } = Math.Max(1.0, proximityRadius);

    public bool IsInsideBounds(GridPosition position) =>
        position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;

    public bool IsBlocked(GridPosition position) => BlockedTiles.Contains(position);

    public RoomBounds? FindRoomAt(GridPosition position) =>
        Rooms.FirstOrDefault(r => r.Contains(position));

    public static GridMapSpec Default() => new(
        width: 64,
        height: 64,
        blockedTiles: new HashSet<GridPosition>(),
        rooms: []);
}
