using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Billing;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Cirvo.Tests;

public class Phase10BillingEntitlementsTests
{
    private static Plan CreateStarterPlan()
    {
        var plan = Plan.Define("starter", "Starter", 0, "USD");
        plan.AddLimit(PlanFeatureKeys.MaxSeats, 10);
        plan.AddLimit(PlanFeatureKeys.MaxSpaces, 2);
        plan.AddLimit(PlanFeatureKeys.RecordingStorageGb, 5);
        plan.AddLimit(PlanFeatureKeys.GuestMinutesPerMonth, 100);
        plan.AddFlag(PlanFeatureKeys.RecordingsEnabled, false);
        plan.AddFlag(PlanFeatureKeys.CsvExportEnabled, true);
        return plan;
    }

    [Fact]
    public async Task Quota_warns_at_80_percent_and_blocks_at_100_percent_without_deleting_data()
    {
        var ct = TestContext.Current.CancellationToken;
        var now = new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);
        var plan = CreateStarterPlan();
        var sub = Subscription.StartTrial(plan.Id, seats: 10, now, trialDays: 14);

        var store = Substitute.For<IBillingStore>();
        store.GetCurrentSubscriptionAsync(ct).Returns(sub);
        store.FindPlanByIdAsync(plan.Id, ct).Returns(plan);
        store.CountActiveSeatsAsync(ct).Returns(7, 10);

        var svc = new EntitlementService(store, clock);

        // 7 + 1 = 8 / 10 => 80% warning, still allowed.
        var at80 = await svc.CheckQuotaAsync(UsageMeterKey.Seats, 1m, ct);
        at80.Allowed.Should().BeTrue();
        at80.IsWarningThresholdReached.Should().BeTrue();
        at80.UtilizationPercent.Should().Be(80m);

        // 10 + 1 = 11 / 10 => blocked with billing.plan_limit_reached.
        var over100 = await svc.CheckQuotaAsync(UsageMeterKey.Seats, 1m, ct);
        over100.Allowed.Should().BeFalse();
        over100.ErrorCode.Should().Be(ErrorCodes.Billing.PlanLimitReached);
    }

    [Fact]
    public async Task Expired_trial_enters_read_only_mode_and_blocks_writes()
    {
        var ct = TestContext.Current.CancellationToken;
        var start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(start.AddDays(15)); // past 14-day trial
        var plan = CreateStarterPlan();
        var sub = Subscription.StartTrial(plan.Id, seats: 10, start, trialDays: 14);

        var store = Substitute.For<IBillingStore>();
        store.GetCurrentSubscriptionAsync(ct).Returns(sub);
        store.FindPlanByIdAsync(plan.Id, ct).Returns(plan);

        var svc = new EntitlementService(store, clock);

        var check = await svc.CheckQuotaAsync(UsageMeterKey.Spaces, 1m, ct);
        check.Allowed.Should().BeFalse();
        check.IsReadOnly.Should().BeTrue();
        check.ErrorCode.Should().Be(ErrorCodes.Organization.ReadOnly);
        (await svc.CanAsync(PlanFeatureKeys.CsvExportEnabled, ct)).Should().BeFalse();
    }

    [Fact]
    public void Subscription_state_machine_enforces_valid_transitions()
    {
        var now = new DateTimeOffset(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
        var plan = CreateStarterPlan();
        var sub = Subscription.StartTrial(plan.Id, seats: 5, now, trialDays: 14);

        sub.Status.Should().Be(SubscriptionStatus.Trial);
        sub.IsWritable.Should().BeTrue();

        sub.Activate(now, BillingInterval.Monthly, seats: 10);
        sub.Status.Should().Be(SubscriptionStatus.Active);
        sub.Seats.Should().Be(10);

        sub.MarkPastDue(now.AddDays(7));
        sub.Status.Should().Be(SubscriptionStatus.PastDue);

        sub.Cancel(now.AddDays(8));
        sub.Status.Should().Be(SubscriptionStatus.Canceled);
        sub.IsReadOnly.Should().BeTrue();

        var invalid = () => sub.MarkPastDue(now.AddDays(10));
        invalid.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Organization_entering_read_only_blocks_content_creation_without_losing_data()
    {
        var org = Organization.Provision("Cairo Academy", "cairo-academy", "Africa/Cairo", "ar", OrganizationStatus.Trial);
        org.CanCreateContent.Should().BeTrue();

        org.EnterReadOnly();
        org.Status.Should().Be(OrganizationStatus.ReadOnly);
        org.CanCreateContent.Should().BeFalse();
    }
}
