using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Infrastructure.Billing;

/// <summary>
/// Evaluates plan features, usage quotas, and read-only enforcement for the current tenant.
/// Seats = active members including mentors; warn at 80%, block new at 100%, never delete data (ADR-011).
/// </summary>
public sealed class EntitlementService(
    IBillingStore store,
    TimeProvider clock) : IEntitlementService
{
    public async Task<bool> CanAsync(string featureKey, CancellationToken cancellationToken = default)
    {
        var (subscription, plan) = await EnsureSubscriptionAndPlanAsync(cancellationToken);
        if (subscription is null || plan is null)
        {
            return false;
        }

        if (IsEffectivelyReadOnly(subscription, clock.GetUtcNow()))
        {
            return false;
        }

        var feature = plan.Features.FirstOrDefault(f => string.Equals(f.FeatureKey, featureKey, StringComparison.OrdinalIgnoreCase));
        return feature?.Enabled ?? true;
    }

    public async Task<long?> GetLimitAsync(UsageMeterKey meterKey, CancellationToken cancellationToken = default)
    {
        var (subscription, plan) = await EnsureSubscriptionAndPlanAsync(cancellationToken);
        if (subscription is null || plan is null)
        {
            return null;
        }

        return ResolveLimit(plan, subscription, meterKey);
    }

    public async Task<EntitlementCheckResult> CheckQuotaAsync(
        UsageMeterKey meterKey,
        decimal additionalAmount = 1m,
        CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var (subscription, plan) = await EnsureSubscriptionAndPlanAsync(cancellationToken);
        if (subscription is null || plan is null)
        {
            return new EntitlementCheckResult(
                Allowed: true,
                Meter: meterKey,
                CurrentUsed: 0m,
                Limit: null,
                ProjectedUsed: additionalAmount,
                UtilizationPercent: 0m,
                IsWarningThresholdReached: false,
                IsReadOnly: false);
        }

        if (IsEffectivelyReadOnly(subscription, now))
        {
            return new EntitlementCheckResult(
                Allowed: false,
                Meter: meterKey,
                CurrentUsed: 0m,
                Limit: 0m,
                ProjectedUsed: additionalAmount,
                UtilizationPercent: 100m,
                IsWarningThresholdReached: true,
                IsReadOnly: true,
                ErrorCode: ErrorCodes.Organization.ReadOnly,
                Message: "Subscription or trial has expired. The organization is in read-only mode.");
        }

        var limit = ResolveLimit(plan, subscription, meterKey);
        var currentUsed = await GetCurrentUsageAsync(meterKey, now, cancellationToken);
        var projected = currentUsed + Math.Max(0m, additionalAmount);

        if (limit is null)
        {
            return new EntitlementCheckResult(
                Allowed: true,
                Meter: meterKey,
                CurrentUsed: currentUsed,
                Limit: null,
                ProjectedUsed: projected,
                UtilizationPercent: 0m,
                IsWarningThresholdReached: false,
                IsReadOnly: false);
        }

        var limitDecimal = (decimal)limit.Value;
        var utilization = limitDecimal > 0m
            ? Math.Round(projected / limitDecimal * 100m, 2, MidpointRounding.AwayFromZero)
            : 100m;
        var warning = utilization >= 80m;
        var allowed = projected <= limitDecimal;

        return new EntitlementCheckResult(
            Allowed: allowed,
            Meter: meterKey,
            CurrentUsed: currentUsed,
            Limit: limitDecimal,
            ProjectedUsed: projected,
            UtilizationPercent: utilization,
            IsWarningThresholdReached: warning,
            IsReadOnly: false,
            ErrorCode: allowed ? null : ErrorCodes.Billing.PlanLimitReached,
            Message: allowed ? null : $"Plan limit reached for {meterKey} ({currentUsed}/{limitDecimal}).");
    }

    public async Task<EntitlementSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var (subscription, plan) = await EnsureSubscriptionAndPlanAsync(cancellationToken);
        if (subscription is null || plan is null)
        {
            return new EntitlementSnapshot(
                PlanCode: PlanSeeder.StarterCode,
                PlanName: "Starter",
                SubscriptionStatus: SubscriptionStatus.Trial,
                IsReadOnly: false,
                TrialEndsAt: null,
                FeatureFlags: new Dictionary<string, bool>(),
                Meters: []);
        }

        var isReadOnly = IsEffectivelyReadOnly(subscription, now);
        var flags = plan.Features
            .Where(f => f.Enabled.HasValue)
            .ToDictionary(f => f.FeatureKey, f => f.Enabled!.Value && !isReadOnly, StringComparer.Ordinal);

        var meters = new List<EntitlementMeterSnapshot>(4);
        foreach (var key in new[] { UsageMeterKey.Seats, UsageMeterKey.Spaces, UsageMeterKey.RecordingStorageGb, UsageMeterKey.GuestMinutes })
        {
            var used = await GetCurrentUsageAsync(key, now, cancellationToken);
            var limit = ResolveLimit(plan, subscription, key);
            decimal? limitDecimal = limit.HasValue ? limit.Value : null;
            var pct = limitDecimal is > 0m ? Math.Round(used / limitDecimal.Value * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
            meters.Add(new EntitlementMeterSnapshot(
                key,
                used,
                limitDecimal,
                pct,
                WarningReached: limitDecimal is > 0m && pct >= 80m,
                LimitReached: limitDecimal is > 0m && used >= limitDecimal.Value));
        }

        return new EntitlementSnapshot(
            plan.Code,
            plan.Name,
            subscription.Status,
            isReadOnly,
            subscription.TrialEndsAt,
            flags,
            meters);
    }

    public async Task RecordUsageAsync(UsageMeterKey meterKey, decimal delta, CancellationToken cancellationToken = default)
    {
        if (delta <= 0m)
        {
            return;
        }

        var now = clock.GetUtcNow();
        var periodStart = new DateOnly(now.Year, now.Month, 1);
        var meter = await store.FindMeterAsync(meterKey, periodStart, cancellationToken);
        if (meter is null)
        {
            var limit = await GetLimitAsync(meterKey, cancellationToken);
            meter = UsageMeter.Open(meterKey, periodStart, limit);
            store.AddUsageMeter(meter);
        }

        meter.Increment(delta, now);
        await store.SaveChangesAsync(cancellationToken);
    }

    public async Task SyncAbsoluteUsageAsync(UsageMeterKey meterKey, decimal currentUsed, CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var periodStart = new DateOnly(now.Year, now.Month, 1);
        var meter = await store.FindMeterAsync(meterKey, periodStart, cancellationToken);
        if (meter is null)
        {
            var limit = await GetLimitAsync(meterKey, cancellationToken);
            meter = UsageMeter.Open(meterKey, periodStart, limit);
            store.AddUsageMeter(meter);
        }

        meter.SetUsage(currentUsed, now);
        await store.SaveChangesAsync(cancellationToken);
    }

    private async Task<(Subscription? Subscription, Plan? Plan)> EnsureSubscriptionAndPlanAsync(CancellationToken cancellationToken)
    {
        var subscription = await store.GetCurrentSubscriptionAsync(cancellationToken);
        if (subscription is null)
        {
            var org = await store.GetCurrentOrganizationAsync(cancellationToken);
            if (org is null)
            {
                return (null, null);
            }

            var defaultPlan = await store.FindPlanByCodeAsync(PlanSeeder.AcademyCode, cancellationToken)
                ?? await store.FindPlanByCodeAsync(PlanSeeder.StarterCode, cancellationToken);
            if (defaultPlan is null)
            {
                return (null, null);
            }

            var now = clock.GetUtcNow();
            var activeSeats = Math.Max(1, await store.CountActiveSeatsAsync(cancellationToken));
            subscription = Subscription.StartTrial(defaultPlan.Id, Math.Max(activeSeats, 15), now, defaultPlan.TrialDays);
            store.AddSubscription(subscription);
            await store.SaveChangesAsync(cancellationToken);
            return (subscription, defaultPlan);
        }

        var plan = await store.FindPlanByIdAsync(subscription.PlanId, cancellationToken);
        return (subscription, plan);
    }

    private async Task<decimal> GetCurrentUsageAsync(UsageMeterKey meterKey, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var periodStart = new DateOnly(now.Year, now.Month, 1);
        return meterKey switch
        {
            UsageMeterKey.Seats => await store.CountActiveSeatsAsync(cancellationToken),
            UsageMeterKey.Spaces => await store.CountActiveWorkspacesAsync(cancellationToken),
            UsageMeterKey.RecordingStorageGb => await store.GetTotalRecordingStorageGbAsync(cancellationToken),
            UsageMeterKey.GuestMinutes => (await store.FindMeterAsync(UsageMeterKey.GuestMinutes, periodStart, cancellationToken))?.Used ?? 0m,
            _ => 0m,
        };
    }

    private static long? ResolveLimit(Plan plan, Subscription subscription, UsageMeterKey meterKey)
    {
        var featureKey = meterKey switch
        {
            UsageMeterKey.Seats => PlanFeatureKeys.MaxSeats,
            UsageMeterKey.Spaces => PlanFeatureKeys.MaxSpaces,
            UsageMeterKey.RecordingStorageGb => PlanFeatureKeys.RecordingStorageGb,
            UsageMeterKey.GuestMinutes => PlanFeatureKeys.GuestMinutesPerMonth,
            _ => null,
        };

        if (featureKey is null)
        {
            return null;
        }

        var featureLimit = plan.Features.FirstOrDefault(f => f.FeatureKey == featureKey)?.LimitValue;
        if (meterKey == UsageMeterKey.Seats)
        {
            // Effective seat cap is the lesser of plan max_seats (if bounded) and contracted seats (when Active).
            if (subscription.Status == SubscriptionStatus.Active)
            {
                return featureLimit.HasValue ? Math.Min(featureLimit.Value, subscription.Seats) : subscription.Seats;
            }
        }

        return featureLimit;
    }

    private static bool IsEffectivelyReadOnly(Subscription subscription, DateTimeOffset now) =>
        subscription.IsReadOnly || subscription.IsTrialExpired(now);
}
