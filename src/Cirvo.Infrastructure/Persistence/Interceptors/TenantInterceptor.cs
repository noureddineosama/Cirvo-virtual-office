using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Cirvo.Infrastructure.Persistence.Interceptors;

/// <summary>Stamps <c>TenantId</c> from the tenant context on insert and rejects any later change to it.</summary>
public sealed class TenantInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Apply(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Apply(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ITenantScoped>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    var current = tenantContext.RequireTenantId().Value;
                    if (entry.Entity.TenantId == Guid.Empty)
                    {
                        entry.Entity.TenantId = current;
                    }
                    else if (entry.Entity.TenantId != current)
                    {
                        throw new InvalidOperationException("Cannot insert an entity for a different tenant than the current one.");
                    }

                    break;
                case EntityState.Modified or EntityState.Deleted:
                    var property = entry.Property(nameof(ITenantScoped.TenantId));
                    if (property.IsModified && !Equals(property.OriginalValue, property.CurrentValue))
                    {
                        throw new InvalidOperationException("TenantId is immutable after insert.");
                    }

                    break;
            }
        }
    }
}
