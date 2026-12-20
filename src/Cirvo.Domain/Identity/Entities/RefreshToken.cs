using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>Rotating refresh token. Only the hash is stored; reuse of a spent token revokes the whole <see cref="FamilyId"/>.</summary>
public sealed class RefreshToken : Entity<RefreshTokenId>
{
    private RefreshToken()
    {
    }

    public UserSession? Session { get; private set; }

    public UserSessionId SessionId { get; private set; }

    public Guid FamilyId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? UsedAt { get; private set; }

    public RefreshTokenId? ReplacedByTokenId { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static RefreshToken Issue(UserSessionId sessionId, Guid familyId, string tokenHash, DateTimeOffset now, DateTimeOffset expiresAt) => new()
    {
        Id = RefreshTokenId.New(),
        SessionId = sessionId,
        FamilyId = familyId,
        TokenHash = Guard.AgainstNullOrWhiteSpace(tokenHash),
        CreatedAt = now,
        ExpiresAt = expiresAt,
    };

    public bool IsUsed => UsedAt is not null;

    public bool IsRevoked => RevokedAt is not null;

    public bool IsReuseCompromise => UsedAt is not null || RevokedAt is not null;

    public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;

    public void MarkUsed(DateTimeOffset now, RefreshTokenId replacedByTokenId)
    {
        UsedAt = now;
        ReplacedByTokenId = replacedByTokenId;
    }

    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;
}
