using Cirvo.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cirvo.Infrastructure.Persistence.Rls;

/// <summary>
/// PostgreSQL row-level security (defense in depth, roadmap §4). The policy reads the
/// <c>app.tenant_id</c> setting that is applied with <c>set_config(..., is_local := true)</c> at the start of every
/// transaction, so it is safe behind PgBouncer transaction pooling. No setting ⇒ NULL ⇒ zero rows (fail closed).
/// </summary>
public static class RlsSql
{
    public const string PolicyName = "tenant_isolation";
    public const string TenantSetting = "app.tenant_id";

    public static IReadOnlyList<string> EnableTenantRls(string schema, string table)
    {
        var qualified = $"\"{schema}\".\"{table}\"";
        const string predicate = "tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid";
        return
        [
            $"ALTER TABLE {qualified} ENABLE ROW LEVEL SECURITY;",
            $"ALTER TABLE {qualified} FORCE ROW LEVEL SECURITY;",
            $"DROP POLICY IF EXISTS {PolicyName} ON {qualified};",
            $"CREATE POLICY {PolicyName} ON {qualified} USING ({predicate}) WITH CHECK ({predicate});",
        ];
    }

    /// <summary>Use in migrations: <c>migrationBuilder.EnableTenantRls("diagnostics", "ping_records");</c></summary>
    public static MigrationBuilder EnableTenantRls(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        foreach (var statement in EnableTenantRls(schema, table))
        {
            migrationBuilder.Sql(statement);
        }

        return migrationBuilder;
    }

    /// <summary>Every table of every <see cref="ITenantScoped"/> entity in the model (used by installers and CI checks).</summary>
    public static IEnumerable<(string Schema, string Table)> TenantTables(DbContext context) =>
        context.GetService<IDesignTimeModel>().Model.GetEntityTypes()
            .Where(e => typeof(ITenantScoped).IsAssignableFrom(e.ClrType) && e.GetTableName() is not null)
            .Select(e => (e.GetSchema() ?? "public", e.GetTableName()!));

    /// <summary>Applies RLS to all tenant tables of a context (integration tests, bootstrap scripts).</summary>
    public static async Task ApplyAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        foreach (var (schema, table) in TenantTables(context))
        {
            foreach (var statement in EnableTenantRls(schema, table))
            {
                await context.Database.ExecuteSqlRawAsync(statement, cancellationToken);
            }
        }
    }
}
