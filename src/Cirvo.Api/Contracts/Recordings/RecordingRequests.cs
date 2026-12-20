namespace Cirvo.Api.Contracts.Recordings;

public sealed record StartRecordingRequest(
    Guid RoomId,
    Guid? ScheduledSessionId = null,
    Guid? TeamId = null);

public sealed record StopRecordingRequest(
    string? TempObjectKey = null,
    long? SizeBytes = null);

public sealed record GiveRecordingConsentRequest(
    string NoticeVersion,
    Guid? GuestIdentityId = null);

public sealed record StartDriveOAuthRequest(string RedirectUri);

public sealed record CompleteDriveOAuthRequest(string Code, string State);
