namespace Cirvo.Domain.Realtime;

public sealed record MoveValidationResult(
    bool IsAccepted,
    GridPosition Position,
    Guid? RoomId,
    string? RejectionReason = null,
    Guid? DeniedRoomId = null)
{
    public static MoveValidationResult Accept(GridPosition position, Guid? roomId) =>
        new(true, position, roomId);

    public static MoveValidationResult Reject(GridPosition currentPosition, string reason, Guid? deniedRoomId = null) =>
        new(false, currentPosition, null, reason, deniedRoomId);
}
