namespace Cirvo.Application.Features.Workspaces;

public sealed record RoomDto(
    Guid Id,
    Guid WorkspaceId,
    string Name,
    string Type,
    int? Capacity,
    string BoundaryJson,
    int SortOrder,
    string Visibility,
    bool GuestsAllowed,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    bool RecordingAllowed);
