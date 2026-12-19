using Cirvo.Application.Context;
using Cirvo.Application.Integration;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Persistence;

public sealed class IdempotencyRecord
{
    public Guid TenantId { get; set; }

    public string Key { get; set; } = string.Empty;

    public string RequestName { get; set; } = string.Empty;

    public string ResponseJson { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}

/// <summary>Shared <c>platform</c> schema: idempotency keys. Not an aggregate store, not tenant-RLS (tenant is part of the key).</summary>
public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public DbSet<IdempotencyRecord> IdempotencyKeys => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("platform");
        modelBuilder.Entity<IdempotencyRecord>(b =>
        {
            b.ToTable("idempotency_keys");
            b.HasKey(x => new { x.TenantId, x.Key, x.RequestName });
            b.Property(x => x.Key).HasMaxLength(200);
            b.Property(x => x.RequestName).HasMaxLength(300);
        });
    }
}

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
