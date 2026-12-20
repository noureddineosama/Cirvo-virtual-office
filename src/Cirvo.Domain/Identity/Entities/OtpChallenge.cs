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

    public static OtpChallenge Issue(UserId? userId, string phoneE164, OtpPurpose purpose, string codeHash, int maxAttempts, DateTimeOffset now, TimeSpan ttl) => new()
    {
        Id = OtpChallengeId.New(),
        UserId = userId,
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        Purpose = purpose,
        CodeHash = Guard.AgainstNullOrWhiteSpace(codeHash),
        Status = OtpStatus.Issued,
        MaxAttempts = maxAttempts,
        CreatedAt = now,
        ExpiresAt = now + ttl,
    };
}
