using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Workspaces.Entities;

/// <summary>Audit trail of every redemption attempt of a link.</summary>
public sealed class AccessLinkUsage : TenantRecord<AccessLinkUsageId>
{
    private AccessLinkUsage()
    {
    }

    public AccessLink? Link { get; private set; }

    public AccessLinkId LinkId { get; private set; }

    public GuestIdentityId? GuestIdentityId { get; private set; }

    public UserId? UserId { get; private set; }

    public string? IpAddress { get; private set; }

    public string? UserAgent { get; private set; }

    public AccessLinkOutcome Outcome { get; private set; }

    public DateTimeOffset UsedAt { get; private set; }

    public static AccessLinkUsage Record(AccessLinkId linkId, AccessLinkOutcome outcome, string? ip, string? userAgent, DateTimeOffset now) => new()
    {
        Id = AccessLinkUsageId.New(),
        LinkId = linkId,
        Outcome = outcome,
        IpAddress = ip,
        UserAgent = userAgent,
        UsedAt = now,
    };
}
