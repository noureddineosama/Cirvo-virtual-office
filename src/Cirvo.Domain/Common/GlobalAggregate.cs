namespace Cirvo.Domain.Common;

/// <summary>Platform-scope aggregate root.</summary>
public abstract class GlobalAggregate<TId> : AggregateRoot<TId>, IAuditable
    where TId : notnull
{
    public DateTimeOffset CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
