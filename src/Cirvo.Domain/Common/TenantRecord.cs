namespace Cirvo.Domain.Common;

/// <summary>Tenant-owned, insert-only record (events, logs, history). No audit columns, no updates by design.</summary>
public abstract class TenantRecord<TId> : Entity<TId>, ITenantScoped
    where TId : notnull
{
    public Guid TenantId { get; set; }
}
