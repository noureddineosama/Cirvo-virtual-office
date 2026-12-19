using Cirvo.Application.Features.Pings;
using Cirvo.Domain.Pings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cirvo.Infrastructure.Persistence.Configurations;

internal sealed class PingRecordConfiguration : IEntityTypeConfiguration<PingRecord>
{
    public void Configure(EntityTypeBuilder<PingRecord> builder)
    {
        builder.ToTable("ping_records");
        // tenant_id leads every key: cross-tenant references are impossible at schema level (roadmap §4).
        builder.HasKey(x => new { x.TenantId, x.Id });
        builder.Property(x => x.Message).HasMaxLength(200).IsRequired();
    }
}

internal sealed class PingReadService(AppDbContext db) : IPingReadService
{
    public Task<PingDto?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.PingRecords.AsNoTracking()
            .Where(p => p.Id == new PingId(id))
            .Select(p => new PingDto(p.Id.Value, p.Message))
            .FirstOrDefaultAsync(cancellationToken);
}
