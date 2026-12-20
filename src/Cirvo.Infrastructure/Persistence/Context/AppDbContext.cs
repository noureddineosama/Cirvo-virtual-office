using System.Linq.Expressions;
using System.Reflection;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Configurations;
using Cirvo.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Persistence.Context;

/// <summary>
/// The single application DbContext (Clean Architecture, one database). Applies: tenant + soft-delete query filters,
/// <c>xmin</c> optimistic concurrency and strongly-typed id converters. Entity mappings live in <c>Persistence/Configurations</c>.
/// </summary>
public sealed partial class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext) : DbContext(options), IUnitOfWork
{
    public DbSet<Cirvo.Domain.Pings.Entities.PingRecord> PingRecords => Set<Cirvo.Domain.Pings.Entities.PingRecord>();

    private static readonly MethodInfo TenantFilterMethod =
        typeof(AppDbContext).GetMethod(nameof(ApplyTenantFilter), BindingFlags.NonPublic | BindingFlags.Static)!;

    private static readonly MethodInfo SoftDeleteFilterMethod =
        typeof(AppDbContext).GetMethod(nameof(ApplySoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!;

    /// <summary>Evaluated by the compiled query filter for every query; <see cref="Guid.Empty"/> matches nothing.</summary>
    internal Guid CurrentTenantId => tenantContext.TenantId?.Value ?? Guid.Empty;

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action,
        Func<T, bool>? commitWhen = null,
        CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is not null)
        {
            return await action(cancellationToken);
        }

        await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
        var result = await action(cancellationToken);
        if (commitWhen is null || commitWhen(result))
        {
            await transaction.CommitAsync(cancellationToken);
        }
        else
        {
            await transaction.RollbackAsync(cancellationToken);
        }

        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("app");
        RegisterDomainEntities(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        NormalizeKeysAndTables(modelBuilder);
        ModelRelationships.Configure(modelBuilder);
        ApplyColumnConventions(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(e => !e.IsOwned() && e.BaseType is null))
        {
            var clr = entityType.ClrType;

            if (typeof(ITenantScoped).IsAssignableFrom(clr))
            {
                TenantFilterMethod.MakeGenericMethod(clr).Invoke(null, [modelBuilder, this]);
            }

            if (typeof(ISoftDeletable).IsAssignableFrom(clr))
            {
                SoftDeleteFilterMethod.MakeGenericMethod(clr).Invoke(null, [modelBuilder]);
            }

            if (typeof(IHasDomainEvents).IsAssignableFrom(clr))
            {
                modelBuilder.Entity(clr).Ignore(nameof(IHasDomainEvents.DomainEvents));
                modelBuilder.Entity(clr).Property<uint>("xmin")
                    .HasColumnName("xmin").HasColumnType("xid").ValueGeneratedOnAddOrUpdate().IsConcurrencyToken();
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ConfigureColumnTypeConventions(configurationBuilder);
        var idTypes = StronglyTypedIdTypes().Distinct();
        foreach (var idType in idTypes)
        {
            var converter = typeof(StronglyTypedIdConverter<>).MakeGenericType(idType);
            configurationBuilder.Properties(idType).HaveConversion(converter);
        }
    }

    /// <summary>Id types to convert to <c>uuid</c>. </summary>
    private IEnumerable<Type> StronglyTypedIdTypes()
    {
        return new[] { typeof(TenantId).Assembly }
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsValueType: true, IsAbstract: false } && typeof(IStronglyTypedId).IsAssignableFrom(t));
    }

    private static void ApplyTenantFilter<TEntity>(ModelBuilder modelBuilder, AppDbContext context)
        where TEntity : class, ITenantScoped
    {
        Expression<Func<TEntity, bool>> filter = e => e.TenantId == context.CurrentTenantId;
        modelBuilder.Entity<TEntity>().HasQueryFilter("Tenant", filter);
    }

    private static void ApplySoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ISoftDeletable
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter("SoftDelete", (Expression<Func<TEntity, bool>>)(e => !e.IsDeleted));
    }
}

