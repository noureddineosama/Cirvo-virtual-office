namespace Cirvo.Domain.Realtime;

/// <summary>Client movement intent sent to the authoritative World Server.</summary>
public readonly record struct MoveIntent(int TargetX, int TargetY, string? Facing = null)
{
    public GridPosition Target => new(TargetX, TargetY);
}
