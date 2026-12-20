using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Cirvo.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Cirvo.TenantIsolationTests;

public class QueryFilterCoverageTests
{
    [Fact]
    public void Every_tenant_scoped_entity_has_the_tenant_query_filter()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model-only")
            .Options;
        using var context = new AppDbContext(options, Substitute.For<ITenantContext>());

        var tenantEntities = context.Model.GetEntityTypes()
            .Where(e => typeof(ITenantScoped).IsAssignableFrom(e.ClrType) && e.BaseType is null)
            .ToList();

        tenantEntities.Should().NotBeEmpty();
        var missing = tenantEntities
            .Where(e => !e.GetDeclaredQueryFilters().Any(f => f.Key == "Tenant"))
            .Select(e => e.ClrType.Name);
        missing.Should().BeEmpty();
    }
}
