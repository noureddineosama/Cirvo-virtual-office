using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>A browser/phone seen for a user; rate limits are keyed per phone number and per device.</summary>
public sealed class Device : Entity<DeviceId>
{
    private Device()
    {
    }

    public UserId? UserId { get; private set; }

    public string FingerprintHash { get; private set; } = string.Empty;

    public string? Label { get; private set; }

    public DateTimeOffset FirstSeenAt { get; private set; }

    public DateTimeOffset LastSeenAt { get; private set; }

    public static Device Seen(UserId? userId, string fingerprintHash, string? label, DateTimeOffset now) => new()
    {
        Id = DeviceId.New(),
        UserId = userId,
        FingerprintHash = Guard.AgainstNullOrWhiteSpace(fingerprintHash),
        Label = label,
        FirstSeenAt = now,
        LastSeenAt = now,
    };

    public void Touch(DateTimeOffset now, string? label = null)
    {
        LastSeenAt = now;
        if (!string.IsNullOrWhiteSpace(label))
        {
            Label = label;
        }
    }

    public void BindToUser(UserId userId) => UserId ??= userId;
}
