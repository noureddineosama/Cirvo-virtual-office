using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Platform.Entities;

/// <summary>Reason-required, time-boxed support access to one organization's data. Every use is also audited.</summary>
public sealed class SupportAccessGrant : GlobalEntity<SupportAccessGrantId>
{
    private SupportAccessGrant()
    {
    }

    public UserId StaffUserId { get; private set; }

    public OrganizationId OrganizationId { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public DateTimeOffset StartsAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static SupportAccessGrant Open(UserId staffUserId, OrganizationId organizationId, string reason, DateTimeOffset now, TimeSpan duration) => new()
    {
        Id = SupportAccessGrantId.New(),
        StaffUserId = staffUserId,
        OrganizationId = organizationId,
        Reason = Guard.AgainstNullOrWhiteSpace(reason),
        StartsAt = now,
        ExpiresAt = now + duration,
    };
}
