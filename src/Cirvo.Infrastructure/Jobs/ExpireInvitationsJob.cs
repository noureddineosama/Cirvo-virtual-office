using Cirvo.Domain.Enums;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>Maintenance job that marks expired pending invitations as <see cref="InvitationStatus.Expired"/>.</summary>
public sealed class ExpireInvitationsJob(AppDbContext db, TimeProvider clock, ILogger<ExpireInvitationsJob> logger)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var expired = await db.Set<Invitation>()
            .Where(i => i.Status == InvitationStatus.Pending && i.ExpiresAt <= now)
            .ToListAsync(cancellationToken);

        foreach (var inv in expired)
        {
            inv.MarkExpired();
        }

        if (expired.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Marked {Count} expired invitations as Expired", expired.Count);
        }
    }
}
