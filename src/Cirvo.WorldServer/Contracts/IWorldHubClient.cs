namespace Cirvo.WorldServer.Contracts;

/// <summary>
/// Strongly-typed Hub -> Client contract matching <c>Docs/contracts/world-server.asyncapi.yaml</c>.
/// Verified by automated contract tests so the hub and AsyncAPI never drift.
/// </summary>
public interface IWorldHubClient
{
    Task Snapshot(WorkspaceSnapshotDto diff);

    Task PresenceChanged(PresenceChangedDto payload);

    Task ProximityChanged(ProximityChangedDto payload);

    Task AccessDenied(Guid roomId, string reason);

    Task ConnectionLost();

    Task Reconnected(string resumeToken);

    Task RecordingStateChanged(RecordingStateChangedDto payload);

    Task GuestRequestPending(GuestRequestEventDto payload);

    Task GuestRequestApproved(GuestRequestEventDto payload);

    Task GuestRequestDenied(GuestRequestEventDto payload);

    Task Kicked(string reason);

    Task PolicyChanged(PolicyChangedDto payload);

    Task NotificationReceived(RealtimeNotificationDto payload);

    Task MessageReceived(ChatMessageDto payload);

    Task TypingChanged(TypingChangedDto payload);
}
