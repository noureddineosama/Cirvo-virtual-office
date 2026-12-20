using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common;
using Cirvo.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NSubstitute;

namespace Cirvo.TenantIsolationTests;

/// <summary>Schema-level guarantees from roadmap section 4: cross-tenant references must be impossible by construction.</summary>
public class SchemaIsolationTests
{
    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=localhost;Database=model-only").Options;
        using var context = new AppDbContext(options, Substitute.For<ITenantContext>());
        return context.Model;
    }

    private static List<IEntityType> TenantEntities(IModel model) =>
        model.GetEntityTypes().Where(e => typeof(ITenantScoped).IsAssignableFrom(e.ClrType)).ToList();

    [Fact]
    public void Every_tenant_table_has_a_composite_primary_key_that_starts_with_tenant_id()
    {
        var offenders = TenantEntities(BuildModel())
            .Where(e => e.FindPrimaryKey()?.Properties[0].Name != nameof(ITenantScoped.TenantId))
            .Select(e => e.ClrType.Name);

        offenders.Should().BeEmpty();
    }

    [Fact]
    public void Foreign_keys_between_tenant_tables_include_tenant_id()
    {
        var offenders = TenantEntities(BuildModel())
            .SelectMany(e => e.GetForeignKeys().Select(fk => (Entity: e, Fk: fk)))
            .Where(x => typeof(ITenantScoped).IsAssignableFrom(x.Fk.PrincipalEntityType.ClrType))
            .Where(x => !x.Fk.Properties.Any(p => p.Name == nameof(ITenantScoped.TenantId)))
            .Select(x => $"{x.Entity.ClrType.Name} -> {x.Fk.PrincipalEntityType.ClrType.Name}");

        offenders.Should().BeEmpty("a tenant row must never be able to reference another tenant's row");
    }

    [Fact]
    public void Tenant_tables_are_never_referenced_by_platform_tables_without_tenant_id()
    {
        var model = BuildModel();
        var offenders = model.GetEntityTypes()
            .Where(e => !typeof(ITenantScoped).IsAssignableFrom(e.ClrType))
            .SelectMany(e => e.GetForeignKeys().Select(fk => (Entity: e, Fk: fk)))
            .Where(x => typeof(ITenantScoped).IsAssignableFrom(x.Fk.PrincipalEntityType.ClrType))
            .Select(x => $"{x.Entity.ClrType.Name} -> {x.Fk.PrincipalEntityType.ClrType.Name}");

        offenders.Should().BeEmpty("platform tables hold no pointers into tenant data");
    }
}
