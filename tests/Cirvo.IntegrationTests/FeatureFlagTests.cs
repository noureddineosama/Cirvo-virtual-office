using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.IntegrationTests;

public class FeatureFlagTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<bool> IsEnabledAsync(Guid? tenant, string feature)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        if (tenant is { } t)
        {
            scope.ServiceProvider.GetRequiredService<ITenantContextAccessor>().Set(new TenantId(t));
        }

        return await scope.ServiceProvider.GetRequiredService<IFeatureGate>().IsEnabledAsync(feature, TestContext.Current.CancellationToken);
    }

    private async Task SetOverrideAsync(Guid tenant, string feature, bool enabled)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantContextAccessor>().Set(new TenantId(tenant));
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.ExecuteInTransactionAsync(
            async ct =>
            {
                db.Add(TenantFeatureFlag.Set(feature, enabled));
                await db.SaveChangesAsync(ct);
                return true;
            },
            commitWhen: null,
            TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Global_default_comes_from_configuration()
    {
        (await IsEnabledAsync(tenant: null, FeatureNames.Messaging)).Should().BeFalse("messaging is off in appsettings.json");
        (await IsEnabledAsync(ApiFactory.TenantA, FeatureNames.TwoFactor)).Should().BeFalse();
    }

    [Fact]
    public async Task A_tenant_override_turns_a_feature_on_for_that_tenant_only()
    {
        await SetOverrideAsync(ApiFactory.TenantA, FeatureNames.GoogleCalendar, enabled: true);

        (await IsEnabledAsync(ApiFactory.TenantA, FeatureNames.GoogleCalendar)).Should().BeTrue();
        (await IsEnabledAsync(ApiFactory.TenantB, FeatureNames.GoogleCalendar)).Should().BeFalse("tenant B has no override");
        (await IsEnabledAsync(tenant: null, FeatureNames.GoogleCalendar)).Should().BeFalse("global default is unchanged");
    }
}
