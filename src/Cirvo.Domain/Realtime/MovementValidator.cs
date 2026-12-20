namespace Cirvo.Domain.Realtime;

/// <summary>
/// Pure, deterministic authoritative movement validator. Enforces map bounds, speed caps,
/// obstacle collisions (including intermediate tiles along the path), and restricted room access.
/// </summary>
public static class MovementValidator
{
    public static MoveValidationResult Validate(
        GridMapSpec map,
        GridPosition current,
        MoveIntent intent,
        TimeSpan elapsedSinceLastMove,
        IReadOnlySet<Guid> allowedRestrictedRooms)
    {
        var target = intent.Target;
        if (!map.IsInsideBounds(target))
        {
            return MoveValidationResult.Reject(current, "out_of_bounds");
        }

        if (map.IsBlocked(target))
        {
            return MoveValidationResult.Reject(current, "collision");
        }

        var distance = current.DistanceTo(target);
        if (distance > 0)
        {
            // Enforce speed cap (minimum 100ms window to allow single-step bursts without enabling teleports).
            var effectiveSeconds = Math.Max(elapsedSinceLastMove.TotalSeconds, 0.125);
            var maxAllowedDistance = Math.Max(1.5, map.MaxTilesPerSecond * effectiveSeconds);
            if (distance > maxAllowedDistance)
            {
                return MoveValidationResult.Reject(current, "speed_exceeded");
            }

            // Check intermediate tiles along the line so players cannot tunnel through walls.
            if (HasBlockedTileOnPath(map, current, target))
            {
                return MoveValidationResult.Reject(current, "collision");
            }
        }

        var room = map.FindRoomAt(target);
        if (room is { IsRestricted: true } && !allowedRestrictedRooms.Contains(room.RoomId))
        {
            return MoveValidationResult.Reject(current, "room_access_denied", room.RoomId);
        }

        return MoveValidationResult.Accept(target, room?.RoomId);
    }

    public static IReadOnlyList<Guid> FindNearbyParticipants(
        GridPosition origin,
        double radius,
        IEnumerable<(Guid ParticipantId, GridPosition Position)> others)
    {
        var nearby = new List<Guid>();
        foreach (var (id, pos) in others)
        {
            if (origin.DistanceTo(pos) <= radius)
            {
                nearby.Add(id);
            }
        }

        return nearby;
    }

    private static bool HasBlockedTileOnPath(GridMapSpec map, GridPosition from, GridPosition to)
    {
        var steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));
        if (steps <= 1)
        {
            return false;
        }

        for (var i = 1; i < steps; i++)
        {
            var t = (double)i / steps;
            var x = (int)Math.Round(from.X + ((to.X - from.X) * t));
            var y = (int)Math.Round(from.Y + ((to.Y - from.Y) * t));
            if (map.IsBlocked(new GridPosition(x, y)))
            {
                return true;
            }
        }

        return false;
    }
}
