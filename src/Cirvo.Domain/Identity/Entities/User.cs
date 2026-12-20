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

    public bool IsLocked(DateTimeOffset now) => LockedUntil is { } until && until > now;

    public void Activate(string passwordHash, DateTimeOffset now)
    {
        PasswordHash = Guard.AgainstNullOrWhiteSpace(passwordHash, nameof(passwordHash));
        Status = UserStatus.Active;
        PhoneVerifiedAt ??= now;
        PasswordChangedAt = now;
        LockedUntil = null;
    }

    public void ChangePassword(string newPasswordHash, DateTimeOffset now)
    {
        PasswordHash = Guard.AgainstNullOrWhiteSpace(newPasswordHash, nameof(newPasswordHash));
        PasswordChangedAt = now;
        LockedUntil = null;
        if (Status == UserStatus.Invited)
        {
            Status = UserStatus.Active;
            PhoneVerifiedAt ??= now;
        }
    }

    public void ChangePhone(string newPhoneE164, DateTimeOffset now)
    {
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(newPhoneE164, nameof(newPhoneE164));
        PhoneVerifiedAt = now;
    }

    public void AcceptTerms(string termsVersion, string privacyVersion, DateTimeOffset now, string? ipAddress)
    {
        TermsVersion = Guard.AgainstNullOrWhiteSpace(termsVersion, nameof(termsVersion));
        PrivacyVersion = Guard.AgainstNullOrWhiteSpace(privacyVersion, nameof(privacyVersion));
        TermsAcceptedAt = now;
        TermsAcceptedIp = ipAddress;
    }

    public void LockUntil(DateTimeOffset until) => LockedUntil = until;

    public void ClearLockout() => LockedUntil = null;

    public void Disable() => Status = UserStatus.Disabled;

    public void Enable() => Status = UserStatus.Active;

    public void SetPreferredLanguage(string language) =>
        PreferredLanguage = Guard.AgainstNullOrWhiteSpace(language, nameof(language));
}
