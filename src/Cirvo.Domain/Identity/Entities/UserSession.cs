using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Domain.Identity.Entities;

/// <summary>One sign-in on one device. Revoking sets <see cref="RevokedAt"/>; all refresh tokens of the session die with it.</summary>
public sealed class UserSession : Entity<UserSessionId>
{
    private UserSession()
    {
    }

    public User? User { get; private set; }

    private readonly List<RefreshToken> _refreshTokens = [];

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens;

    public UserId UserId { get; private set; }

    public OrganizationId? OrganizationId { get; private set; }

    public DeviceId? DeviceId { get; private set; }

    public string? UserAgent { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset LastSeenAt { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public string? RevokedReason { get; private set; }

    public UserId? RevokedByUserId { get; private set; }

    public static UserSession Start(UserId userId, OrganizationId? organizationId, DeviceId? deviceId, string? userAgent, string? ip, DateTimeOffset now, DateTimeOffset expiresAt) => new()
    {
        Id = UserSessionId.New(),
        UserId = userId,
        OrganizationId = organizationId,
        DeviceId = deviceId,
        UserAgent = userAgent,
        IpAddress = ip,
        CreatedAt = now,
        LastSeenAt = now,
        ExpiresAt = expiresAt,
    };

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public bool IsIdleExpired(DateTimeOffset now, TimeSpan idleTimeout) => now - LastSeenAt > idleTimeout;

    public void Touch(DateTimeOffset now) => LastSeenAt = now;

    public void Revoke(DateTimeOffset now, string reason, UserId? revokedByUserId = null)
    {
        if (RevokedAt is not null)
        {
            return;
        }

        RevokedAt = now;
        RevokedReason = reason;
        RevokedByUserId = revokedByUserId;
    }
}
