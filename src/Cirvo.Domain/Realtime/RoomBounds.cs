namespace Cirvo.Domain.Realtime;

/// <summary>Axis-aligned room boundary on the 2D logical grid.</summary>
public sealed record RoomBounds(
    Guid RoomId,
    int MinX,
    int MinY,
    int MaxX,
    int MaxY,
    bool IsRestricted)
{
    public bool Contains(GridPosition position) =>
        position.X >= MinX && position.X <= MaxX && position.Y >= MinY && position.Y <= MaxY;
}
