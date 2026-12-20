using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Persistence.Rls;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cirvo.Tests;

/// <summary>
/// Docker-free guard for database-level multi-tenancy: renders the SQL of all migrations (no database needed) and checks that
/// every tenant table gets the organization foreign key, forced row-level security and the isolation policy. The Docker-based
/// isolation suite proves the behavior; this test makes sure nobody ships a migration that forgets the protection.
/// </summary>
public class TenantIsolationMigrationTests
{
    private static string MigrationScript()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused;Password=unused", npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        using var context = new AppDbContext(options, new NoTenant());
        return context.GetService<IMigrator>().GenerateScript();
    }

    [Fact]
    public void Every_tenant_table_is_protected_by_the_migrations()
    {
        var script = MigrationScript();
        using var context = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=localhost;Database=unused").UseSnakeCaseNamingConvention().Options,
            new NoTenant());
        var tenantTables = RlsSql.TenantTables(context).ToList();

        tenantTables.Should().NotBeEmpty();
        foreach (var (schema, table) in tenantTables)
        {
            var qualified = $"\"{schema}\".\"{table}\"";
            script.Should().Contain($"ALTER TABLE {qualified} ENABLE ROW LEVEL SECURITY;", $"{table} must have row-level security");
            script.Should().Contain($"ALTER TABLE {qualified} FORCE ROW LEVEL SECURITY;", $"{table} must force row-level security");
            script.Should().Contain($"CREATE POLICY {RlsSql.PolicyName} ON {qualified}", $"{table} must have the isolation policy");
            script.Should().Contain(TenantOwnershipSql.AddForeignKey(schema, table), $"{table} must reference its organization");
        }
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException("Script generation runs without a tenant.");
    }
}
