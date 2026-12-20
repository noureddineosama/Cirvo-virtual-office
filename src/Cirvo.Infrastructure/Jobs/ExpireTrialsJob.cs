using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Transitions expired trials to Expired + organization ReadOnly without deleting any data (ADR-011).
/// </summary>
public sealed class ExpireTrialsJob(
    AppDbContext db,
    ITenantContextAccessor tenantContext,
    TimeProvider clock,
    ILogger<ExpireTrialsJob> logger)
{
    public async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var trialOrgs = await db.Set<Organization>()
            .Where(o => o.Status == OrganizationStatus.Trial)
            .ToListAsync(cancellationToken);

        var expiredCount = 0;
        foreach (var org in trialOrgs)
        {
            tenantContext.Set(new TenantId(org.Id.Value));
            var subscription = await db.Set<Subscription>()
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var trialExpired = subscription is not null
                ? subscription.IsTrialExpired(now)
                : org.TrialEndsAt is { } end && now >= end;

            if (!trialExpired)
            {
                continue;
            }

            if (subscription is { Status: SubscriptionStatus.Trial })
            {
                subscription.Expire();
            }

            org.EnterReadOnly();
            expiredCount++;
            await db.SaveChangesAsync(cancellationToken);
        }

        if (expiredCount > 0)
        {
            logger.LogInformation("Transitioned {Count} expired trial organizations to ReadOnly mode", expiredCount);
        }

        return expiredCount;
    }
}
