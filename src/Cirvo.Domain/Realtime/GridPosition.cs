namespace Cirvo.Domain.Realtime;

/// <summary>Discrete 2D logical grid coordinate in a virtual workspace. Camera zoom and rotation are client-only concerns.</summary>
public readonly record struct GridPosition(int X, int Y)
{
    public double DistanceTo(GridPosition other)
    {
        var dx = (double)(X - other.X);
        var dy = (double)(Y - other.Y);
        return Math.Sqrt((dx * dx) + (dy * dy));
    }

    public int ManhattanDistanceTo(GridPosition other) =>
        Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
}
