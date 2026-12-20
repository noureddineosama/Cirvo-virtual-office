using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfBillingStore(AppDbContext db, ITenantContext tenantContext) : IBillingStore
{
    public async Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return null;
        }

        return await db.Set<Organization>()
            .FirstOrDefaultAsync(o => o.Id == new OrganizationId(tenantId.Value), cancellationToken);
    }

    public async Task<IReadOnlyList<Plan>> ListPlansAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Plan>().Include(p => p.Features).ToListAsync(cancellationToken);

    public async Task<Plan?> FindPlanByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        await db.Set<Plan>()
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);

    public async Task<Plan?> FindPlanByIdAsync(PlanId id, CancellationToken cancellationToken = default) =>
        await db.Set<Plan>()
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Subscription?> GetCurrentSubscriptionAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Subscription>()
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<UsageMeter>> ListMetersForPeriodAsync(DateOnly periodStart, CancellationToken cancellationToken = default) =>
        await db.Set<UsageMeter>()
            .Where(m => m.PeriodStart == periodStart)
            .ToListAsync(cancellationToken);

    public async Task<UsageMeter?> FindMeterAsync(UsageMeterKey key, DateOnly periodStart, CancellationToken cancellationToken = default) =>
        await db.Set<UsageMeter>()
            .FirstOrDefaultAsync(m => m.Key == key && m.PeriodStart == periodStart, cancellationToken);

    public async Task<IReadOnlyList<Invoice>> ListInvoicesAsync(CancellationToken cancellationToken = default) =>
        await db.Set<Invoice>()
            .OrderByDescending(i => i.IssuedAt)
            .ToListAsync(cancellationToken);

    public async Task<Invoice?> FindInvoiceByIdAsync(InvoiceId id, CancellationToken cancellationToken = default) =>
        await db.Set<Invoice>()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public Task<int> CountActiveSeatsAsync(CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>()
            .CountAsync(m => m.Status == MembershipStatus.Active, cancellationToken);

    public Task<int> CountActiveWorkspacesAsync(CancellationToken cancellationToken = default) =>
        db.Set<Workspace>().CountAsync(cancellationToken);

    public async Task<decimal> GetTotalRecordingStorageGbAsync(CancellationToken cancellationToken = default)
    {
        var totalBytes = await db.Set<Recording>()
            .Where(r => r.Status != RecordingStatus.Deleted && r.SizeBytes.HasValue)
            .SumAsync(r => r.SizeBytes ?? 0L, cancellationToken);
        return Math.Round((decimal)totalBytes / (1024m * 1024m * 1024m), 4, MidpointRounding.AwayFromZero);
    }

    public void AddPlan(Plan plan) => db.Set<Plan>().Add(plan);

    public void AddSubscription(Subscription subscription) => db.Set<Subscription>().Add(subscription);

    public void AddUsageMeter(UsageMeter meter) => db.Set<UsageMeter>().Add(meter);

    public void AddInvoice(Invoice invoice) => db.Set<Invoice>().Add(invoice);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
