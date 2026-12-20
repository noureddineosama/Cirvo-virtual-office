namespace Cirvo.Application.Features.Realtime;

public sealed record RealtimeTicketDto(
    string Ticket,
    string HubUrl,
    Guid WorkspaceId,
    DateTimeOffset ExpiresAt);

public sealed record WorkspacePresenceParticipantDto(
    Guid ParticipantId,
    string State,
    DateTimeOffset UpdatedAt);

public sealed record WorkspacePresenceDto(
    Guid WorkspaceId,
    int ActiveCount,
    IReadOnlyList<WorkspacePresenceParticipantDto> Participants);

public sealed record MediaTokenDto(
    string Token,
    string ServerUrl,
    string RoomName,
    bool CanPublishAudio,
    bool CanPublishVideo,
    bool CanPublishScreen,
    bool CanSubscribe,
    DateTimeOffset ExpiresAt);

public sealed record LiveKitWebhookResultDto(
    bool Accepted,
    bool Duplicate,
    string EventType);
