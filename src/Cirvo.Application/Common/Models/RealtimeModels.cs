namespace Cirvo.Application.Common.Models;

/// <summary>Single-use ticket payload exchanged when opening a World Server SignalR connection (never puts JWT in URL).</summary>
public sealed record RealtimeTicketPayload(
    Guid TenantId,
    Guid WorkspaceId,
    Guid ParticipantId,
    string DisplayName,
    string RoleCode,
    bool IsGuest,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<Guid> AllowedRestrictedRoomIds,
    bool AllowMicrophone,
    bool AllowCamera,
    bool AllowScreenShare,
    DateTimeOffset ExpiresAt);

public sealed record MediaTokenRequest(
    string RoomName,
    string ParticipantIdentity,
    string ParticipantName,
    bool CanPublishAudio,
    bool CanPublishVideo,
    bool CanPublishScreen,
    bool CanSubscribe,
    bool CanPublishData,
    TimeSpan Ttl);

public sealed record MediaTokenResult(
    string Token,
    string ServerUrl,
    string RoomName,
    DateTimeOffset ExpiresAt);

public enum ModerationAction
{
    Mute,
    Remove,
    Kick,
    Ban,
}
