using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>Reserved for two-step verification ("Soon" in the design): schema exists, behavior is not implemented.</summary>
public sealed class TotpCredential : GlobalEntity<TotpCredentialId>
{
    private TotpCredential()
    {
    }

    public UserId UserId { get; private set; }

    /// <summary>Secret encrypted with the data-protection key ring; never stored in plain text.</summary>
    public string SecretEncrypted { get; private set; } = string.Empty;

    public DateTimeOffset? ConfirmedAt { get; private set; }

    public DateTimeOffset? LastUsedAt { get; private set; }

    public static TotpCredential Enroll(UserId userId, string secretEncrypted) => new()
    {
        Id = TotpCredentialId.New(),
        UserId = userId,
        SecretEncrypted = Guard.AgainstNullOrWhiteSpace(secretEncrypted),
    };
}
