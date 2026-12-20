namespace Cirvo.WorldServer.Contracts;

public sealed record MoveIntentDto(int TargetX, int TargetY, string? Facing = null);

public sealed record ParticipantStateDto(
    Guid ParticipantId,
    string DisplayName,
    string RoleCode,
    bool IsGuest,
    int X,
    int Y,
    string Facing,
    Guid? RoomId,
    string PresenceState,
    bool OnBreak);

public sealed record WorkspaceSnapshotDto(
    Guid WorkspaceId,
    long Sequence,
    string ResumeToken,
    IReadOnlyList<ParticipantStateDto> Participants);

public sealed record PresenceChangedDto(
    Guid ParticipantId,
    string State,
    bool OnBreak,
    DateTimeOffset UpdatedAt);

public sealed record ProximityChangedDto(
    Guid ParticipantId,
    IReadOnlyList<Guid> NearbyParticipantIds);

public sealed record RecordingStateChangedDto(
    Guid RoomId,
    Guid RecordingId,
    bool IsRecording,
    bool ConsentRequired,
    string? NoticeVersion);

public sealed record GuestRequestEventDto(
    Guid RequestId,
    Guid RoomId,
    Guid GuestId,
    string DisplayName,
    string Status);

public sealed record PolicyChangedDto(
    int HeartbeatSeconds,
    int ReconnectGraceSeconds);

public sealed record RealtimeNotificationDto(
    Guid NotificationId,
    string Type,
    string Title,
    string Body,
    DateTimeOffset CreatedAt);

public sealed record ChatMessageDto(
    Guid ChannelId,
    Guid MessageId,
    Guid SenderMemberId,
    string Body,
    DateTimeOffset SentAt,
    DateTimeOffset? EditedAt,
    bool IsDeleted);

public sealed record TypingChangedDto(
    Guid ChannelId,
    Guid ParticipantId,
    string DisplayName,
    bool IsTyping);
