using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>A person who can sign in. Global (not tenant-owned): one user can belong to several organizations.</summary>
public sealed class User : GlobalAggregate<UserId>
{
    private readonly List<UserSession> _sessions = [];

    private User()
    {
    }

    public IReadOnlyCollection<UserSession> Sessions => _sessions;

    public string PhoneE164 { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public string? PasswordHash { get; private set; }

    public UserStatus Status { get; private set; }

    public DateTimeOffset? PhoneVerifiedAt { get; private set; }

    public string? PreferredLanguage { get; private set; }

    public string? TermsVersion { get; private set; }

    public string? PrivacyVersion { get; private set; }

    public DateTimeOffset? TermsAcceptedAt { get; private set; }

    public string? TermsAcceptedIp { get; private set; }

    public DateTimeOffset? PasswordChangedAt { get; private set; }

    public DateTimeOffset? LockedUntil { get; private set; }

    /// <summary>Creates a user in the <see cref="UserStatus.Invited"/> state; the phone number is verified and a password set later.</summary>
    public static User Invite(string phoneE164, string fullName) =>
        new()
        {
            Id = UserId.New(),
            PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164, nameof(phoneE164)),
            FullName = Guard.AgainstNullOrWhiteSpace(fullName, nameof(fullName)),
            Status = UserStatus.Invited,
        };
}
