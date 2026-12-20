using Cirvo.Domain.Common;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Repository for aggregate roots only (CQRS write side). Reads use query services / projections.</summary>
public interface IRepository<T> : IReadRepository<T>
    where T : class, IHasDomainEvents
{
    Task<T?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
        where TId : notnull;

    void Add(T aggregate);

    void Remove(T aggregate);
}
