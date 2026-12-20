using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>Every sign-in attempt, kept 30 days for abuse detection and forensics. Insert-only.</summary>
public sealed class LoginAttempt : GlobalRecord<LoginAttemptId>
{
    private LoginAttempt()
    {
    }

    public string PhoneE164 { get; private set; } = string.Empty;

    public DeviceId? DeviceId { get; private set; }

    public string? IpAddress { get; private set; }

    public bool Succeeded { get; private set; }

    public LoginFailureReason FailureReason { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public static LoginAttempt Record(string phoneE164, DeviceId? deviceId, string? ip, bool succeeded, LoginFailureReason reason, DateTimeOffset now) => new()
    {
        Id = LoginAttemptId.New(),
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        DeviceId = deviceId,
        IpAddress = ip,
        Succeeded = succeeded,
        FailureReason = reason,
        OccurredAt = now,
    };
}
