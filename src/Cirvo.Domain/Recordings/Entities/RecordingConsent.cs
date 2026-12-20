using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Recordings.Entities;

/// <summary>"I agree to be recorded" captured per participant.</summary>
public sealed class RecordingConsent : TenantRecord<RecordingConsentId>
{
    private RecordingConsent()
    {
    }

    public Recording? Recording { get; private set; }

    public RecordingId RecordingId { get; private set; }

    public MemberId? MemberId { get; private set; }

    public GuestIdentityId? GuestIdentityId { get; private set; }

    public string NoticeVersion { get; private set; } = string.Empty;

    public DateTimeOffset ConsentedAt { get; private set; }

    public string? IpAddress { get; private set; }

    public static RecordingConsent Give(RecordingId recordingId, MemberId? memberId, GuestIdentityId? guestId, string noticeVersion, string? ip, DateTimeOffset now) => new()
    {
        Id = RecordingConsentId.New(),
        RecordingId = recordingId,
        MemberId = memberId,
        GuestIdentityId = guestId,
        NoticeVersion = Guard.AgainstNullOrWhiteSpace(noticeVersion),
        IpAddress = ip,
        ConsentedAt = now,
    };
}
