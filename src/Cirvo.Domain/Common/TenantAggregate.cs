namespace Cirvo.Domain.Common;

/// <summary>Tenant-owned aggregate root (raises domain events, optimistic concurrency via <c>xmin</c>).</summary>
public abstract class TenantAggregate<TId> : AggregateRoot<TId>, ITenantScoped, IAuditable
    where TId : notnull
{
    public Guid TenantId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
