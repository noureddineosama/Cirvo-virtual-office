namespace Cirvo.Domain.Common;

/// <summary>Platform-scope insert-only record.</summary>
public abstract class GlobalRecord<TId> : Entity<TId>
    where TId : notnull
{
}
