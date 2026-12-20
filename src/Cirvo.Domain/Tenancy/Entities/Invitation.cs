using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Tenancy.Entities;

/// <summary>SMS invitation. The token is single use; only its hash is stored. Resend rotates the token.</summary>
public sealed class Invitation : TenantAggregate<InvitationId>
{
    private Invitation()
    {
    }

    public InvitationBatch? Batch { get; private set; }

    public InvitationBatchId? BatchId { get; private set; }

    public string PhoneE164 { get; private set; } = string.Empty;

    public TeamId? TeamId { get; private set; }

    public RoleId RoleId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public InvitationStatus Status { get; private set; }

    public MemberId InvitedByMemberId { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? LastSentAt { get; private set; }

    public int ResendCount { get; private set; }

    public DateTimeOffset? AcceptedAt { get; private set; }

    public UserId? AcceptedByUserId { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static Invitation Create(InvitationBatchId? batchId, string phoneE164, TeamId? teamId, RoleId roleId, string tokenHash, MemberId invitedBy, DateTimeOffset expiresAt) => new()
    {
        Id = InvitationId.New(),
        BatchId = batchId,
        PhoneE164 = Guard.AgainstNullOrWhiteSpace(phoneE164),
        TeamId = teamId,
        RoleId = roleId,
        TokenHash = Guard.AgainstNullOrWhiteSpace(tokenHash),
        Status = InvitationStatus.Pending,
        InvitedByMemberId = invitedBy,
        ExpiresAt = expiresAt,
    };

    public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;

    public bool CanAccept(DateTimeOffset now) => Status == InvitationStatus.Pending && !IsExpired(now);

    public void Accept(UserId userId, DateTimeOffset now)
    {
        Status = InvitationStatus.Accepted;
        AcceptedByUserId = userId;
        AcceptedAt = now;
    }

    public void Resend(string newTokenHash, DateTimeOffset newExpiresAt, DateTimeOffset now)
    {
        TokenHash = Guard.AgainstNullOrWhiteSpace(newTokenHash);
        ExpiresAt = newExpiresAt;
        LastSentAt = now;
        ResendCount++;
    }

    public void Revoke(DateTimeOffset now)
    {
        Status = InvitationStatus.Revoked;
        RevokedAt = now;
    }

    public void MarkExpired() => Status = InvitationStatus.Expired;
}
