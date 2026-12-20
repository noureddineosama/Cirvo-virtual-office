using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>Separate identity for guests; never carries student/mentor privileges.</summary>
public sealed class GuestIdentity : TenantEntity<GuestIdentityId>
{
    private GuestIdentity()
    {
    }

    public AccessLink? AccessLink { get; private set; }

    public AccessLinkId AccessLinkId { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; private set; }

    public static GuestIdentity Admit(AccessLinkId linkId, string displayName, DateTimeOffset expiresAt) => new()
    {
        Id = GuestIdentityId.New(),
        AccessLinkId = linkId,
        DisplayName = Guard.AgainstNullOrWhiteSpace(displayName),
        ExpiresAt = expiresAt,
    };
}
