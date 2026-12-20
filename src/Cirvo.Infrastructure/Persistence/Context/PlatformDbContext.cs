using Cirvo.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Persistence.Context;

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
