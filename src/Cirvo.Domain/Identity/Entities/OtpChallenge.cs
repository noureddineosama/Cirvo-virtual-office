using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>One-time code (6 digits, 5 min TTL, single use, max attempts). Only the hash is stored.</summary>
public sealed class OtpChallenge : Entity<OtpChallengeId>
{
    private OtpChallenge()
    {
    }

    public UserId? UserId { get; private set; }

    public string PhoneE164 { get; private set; } = string.Empty;

    public OtpPurpose Purpose { get; private set; }

    public string CodeHash { get; private set; } = string.Empty;

    public OtpStatus Status { get; private set; }

    public int AttemptCount { get; private set; }

    public int MaxAttempts { get; private set; }

    public DeviceId? DeviceId { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? VerifiedAt { get; private set; }

    public static OtpChallenge Issue(UserId? userId, string phoneE164, OtpPurpose purpose, string codeHash, int maxAttempts, DateTimeOffset now, TimeSpan ttl, DeviceId? deviceId = null, string? ipAddress = null) => new()
    {
        Id = OtpChallengeId.New(),
        UserId = userId,
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        Purpose = purpose,
        CodeHash = Guard.AgainstNullOrWhiteSpace(codeHash),
        Status = OtpStatus.Issued,
        MaxAttempts = maxAttempts,
        DeviceId = deviceId,
        IpAddress = ipAddress,
        CreatedAt = now,
        ExpiresAt = now + ttl,
    };

    public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;

    public bool IsLocked => Status == OtpStatus.Locked || AttemptCount >= MaxAttempts;

    public bool IsUsable(DateTimeOffset now) => Status == OtpStatus.Issued && !IsExpired(now) && AttemptCount < MaxAttempts;

    public void RecordFailedAttempt()
    {
        AttemptCount++;
        if (AttemptCount >= MaxAttempts)
        {
            Status = OtpStatus.Locked;
        }
    }

    public void MarkExpired() => Status = OtpStatus.Expired;

    public void MarkVerified(DateTimeOffset now)
    {
        Status = OtpStatus.Verified;
        VerifiedAt = now;
    }
}
