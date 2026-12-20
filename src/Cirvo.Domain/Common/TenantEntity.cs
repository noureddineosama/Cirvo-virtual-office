namespace Cirvo.Domain.Common;

/// <summary>Tenant-owned, mutable entity: composite key (tenant_id, id), audit columns, tenant filter + RLS.</summary>
public abstract class TenantEntity<TId> : Entity<TId>, ITenantScoped, IAuditable
    where TId : notnull
{
    public Guid TenantId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
