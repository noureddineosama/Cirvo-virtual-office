using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

/// <summary>Generic aggregate repository. Specifications encapsulate filters; no <c>IQueryable</c> leaks out.</summary>
public class EfRepository<TAggregate>(AppDbContext context) : IRepository<TAggregate>
    where TAggregate : class, IHasDomainEvents
{
    protected AppDbContext Context { get; } = context;

    public async Task<TAggregate?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
        where TId : notnull =>
        await Context.Set<TAggregate>().FindAsync([id], cancellationToken);

    public Task<TAggregate?> FirstOrDefaultAsync(ISpecification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        Context.Set<TAggregate>().WithSpecification(specification).FirstOrDefaultAsync(cancellationToken);

    public Task<List<TAggregate>> ListAsync(ISpecification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        Context.Set<TAggregate>().WithSpecification(specification).ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(ISpecification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        Context.Set<TAggregate>().WithSpecification(specification).AnyAsync(cancellationToken);

    public Task<int> CountAsync(ISpecification<TAggregate> specification, CancellationToken cancellationToken = default) =>
        Context.Set<TAggregate>().WithSpecification(specification).CountAsync(cancellationToken);

    public void Add(TAggregate aggregate) => Context.Set<TAggregate>().Add(aggregate);

    public void Remove(TAggregate aggregate) => Context.Set<TAggregate>().Remove(aggregate);
}
