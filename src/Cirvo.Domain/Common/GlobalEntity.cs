namespace Cirvo.Domain.Common;

/// <summary>Platform-scope (not tenant-owned) mutable entity.</summary>
public abstract class GlobalEntity<TId> : Entity<TId>, IAuditable
    where TId : notnull
{
    public DateTimeOffset CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
