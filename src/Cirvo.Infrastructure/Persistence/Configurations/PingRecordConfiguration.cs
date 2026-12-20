using Cirvo.Domain.Pings.Entities;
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
