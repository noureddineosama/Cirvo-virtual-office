using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Identity;

/// <summary>
/// Validates whether a JWT's <c>sid</c> claim belongs to an active (non-revoked, non-expired) session.
/// Uses Redis for instant revocation propagation across instances with PostgreSQL fallback.
/// </summary>
internal sealed class RedisSessionValidator(
    IConnectionMultiplexer redis,
    AppDbContext db,
    TimeProvider clock) : ISessionValidator
{
    private static readonly TimeSpan ActiveCacheTtl = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan RevokedCacheTtl = TimeSpan.FromMinutes(15);

    private static string RevokedKey(UserSessionId id) => $"auth:session:revoked:{id.Value:N}";

    private static string ActiveKey(UserSessionId id) => $"auth:session:active:{id.Value:N}";

    public async Task<bool> IsSessionActiveAsync(UserSessionId sessionId, CancellationToken cancellationToken = default)
    {
        var cache = redis.GetDatabase();
        if (await cache.KeyExistsAsync(RevokedKey(sessionId)))
        {
            return false;
        }

        if (await cache.KeyExistsAsync(ActiveKey(sessionId)))
        {
            return true;
        }

        var now = clock.GetUtcNow();
        var active = await db.Set<UserSession>()
            .AsNoTracking()
            .AnyAsync(s => s.Id == sessionId && s.RevokedAt == null && s.ExpiresAt > now, cancellationToken);

        if (active)
        {
            await cache.StringSetAsync(ActiveKey(sessionId), "1", ActiveCacheTtl);
        }
        else
        {
            await cache.StringSetAsync(RevokedKey(sessionId), "1", RevokedCacheTtl);
        }

        return active;
    }

    public async Task InvalidateSessionAsync(UserSessionId sessionId, CancellationToken cancellationToken = default)
    {
        var cache = redis.GetDatabase();
        await cache.KeyDeleteAsync(ActiveKey(sessionId));
        await cache.StringSetAsync(RevokedKey(sessionId), "1", RevokedCacheTtl);
    }

    public async Task InvalidateSessionsAsync(IEnumerable<UserSessionId> sessionIds, CancellationToken cancellationToken = default)
    {
        var cache = redis.GetDatabase();
        foreach (var id in sessionIds)
        {
            await cache.KeyDeleteAsync(ActiveKey(id));
            await cache.StringSetAsync(RevokedKey(id), "1", RevokedCacheTtl);
        }
    }
}
