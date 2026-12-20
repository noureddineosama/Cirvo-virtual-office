using Cirvo.Application.Common.Interfaces;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Idempotency;

internal sealed class EfIdempotencyStore(PlatformDbContext db, ITenantContext tenantContext, TimeProvider timeProvider) : IIdempotencyStore
{
    public async Task<string?> TryGetAsync(string key, string requestName, CancellationToken cancellationToken)
    {
        var tenant = tenantContext.RequireTenantId().Value;
        return await db.IdempotencyKeys
            .Where(x => x.TenantId == tenant && x.Key == key && x.RequestName == requestName)
            .Select(x => x.ResponseJson)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveAsync(string key, string requestName, string responseJson, CancellationToken cancellationToken)
    {
        db.IdempotencyKeys.Add(new IdempotencyRecord
        {
            TenantId = tenantContext.RequireTenantId().Value,
            Key = key,
            RequestName = requestName,
            ResponseJson = responseJson,
            CreatedAt = timeProvider.GetUtcNow(),
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
