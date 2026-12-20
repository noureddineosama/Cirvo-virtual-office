using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>One "paste phone numbers, one per line" bulk-invite action.</summary>
public sealed class InvitationBatch : TenantEntity<InvitationBatchId>
{
    private InvitationBatch()
    {
    }

    private readonly List<Invitation> _invitations = [];

    public IReadOnlyCollection<Invitation> Invitations => _invitations;

    public MemberId CreatedByMemberId { get; private set; }

    public TeamId? TeamId { get; private set; }

    public RoleId RoleId { get; private set; }

    public int TotalCount { get; private set; }

    public int AcceptedCount { get; private set; }

    public static InvitationBatch Start(MemberId createdBy, TeamId? teamId, RoleId roleId, int total) => new()
    {
        Id = InvitationBatchId.New(),
        CreatedByMemberId = createdBy,
        TeamId = teamId,
        RoleId = roleId,
        TotalCount = total,
    };
}
