using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Tenancy.Entities;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Persistence abstraction for Phase 10 Billing & Entitlements.</summary>
public interface IBillingStore
{
    Task<Organization?> GetCurrentOrganizationAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Plan>> ListPlansAsync(CancellationToken cancellationToken = default);

    Task<Plan?> FindPlanByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<Plan?> FindPlanByIdAsync(PlanId id, CancellationToken cancellationToken = default);

    Task<Subscription?> GetCurrentSubscriptionAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsageMeter>> ListMetersForPeriodAsync(DateOnly periodStart, CancellationToken cancellationToken = default);

    Task<UsageMeter?> FindMeterAsync(UsageMeterKey key, DateOnly periodStart, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Invoice>> ListInvoicesAsync(CancellationToken cancellationToken = default);

    Task<Invoice?> FindInvoiceByIdAsync(InvoiceId id, CancellationToken cancellationToken = default);

    Task<int> CountActiveSeatsAsync(CancellationToken cancellationToken = default);

    Task<int> CountActiveWorkspacesAsync(CancellationToken cancellationToken = default);

    Task<decimal> GetTotalRecordingStorageGbAsync(CancellationToken cancellationToken = default);

    void AddPlan(Plan plan);

    void AddSubscription(Subscription subscription);

    void AddUsageMeter(UsageMeter meter);

    void AddInvoice(Invoice invoice);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
