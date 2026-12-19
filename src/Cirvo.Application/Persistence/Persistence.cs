using Ardalis.Specification;
using Cirvo.Domain.Primitives;

namespace Cirvo.Application.Persistence;

public interface IReadRepository<T>
    where T : class
{
    Task<T?> FirstOrDefaultAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);

    Task<List<T>> ListAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);

    Task<int> CountAsync(ISpecification<T> specification, CancellationToken cancellationToken = default);
}

/// <summary>Repository for aggregate roots only (CQRS write side). Reads use query services / projections.</summary>
public interface IRepository<T> : IReadRepository<T>
    where T : class, IHasDomainEvents
{
    Task<T?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
        where TId : notnull;

    void Add(T aggregate);

    void Remove(T aggregate);
}

/// <summary>Transaction boundary of one module database. Called only by the TransactionBehavior.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Runs <paramref name="action"/> in one DB transaction with the tenant context applied (RLS).</summary>
    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        Func<T, bool>? commitWhen = null,
        CancellationToken cancellationToken = default);
}

