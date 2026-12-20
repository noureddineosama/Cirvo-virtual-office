using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cirvo.Infrastructure.Persistence.Rls;

/// <summary>
/// Foreign key <c>tenant_id → organizations(id)</c> on every tenant table, so tenant data can never be orphaned or point to a
/// non-existent organization. It is emitted as SQL (not modelled in EF) because <c>TenantId</c> is a plain <see cref="Guid"/>
/// while the organization key is the strongly-typed <c>OrganizationId</c>; EF requires identical CLR types for a modelled key.
/// </summary>
public static class TenantOwnershipSql
{
    public static string ConstraintName(string table) => $"fk_{table}_organizations_tenant_id";

    public static string AddForeignKey(string schema, string table) =>
        $"ALTER TABLE \"{schema}\".\"{table}\" ADD CONSTRAINT \"{ConstraintName(table)}\" " +
        $"FOREIGN KEY (tenant_id) REFERENCES \"{schema}\".organizations (id) ON DELETE RESTRICT;";

    /// <summary>
    /// Tenant tables = tables that have a <c>TenantId</c> property. Detected by property name (not CLR type) so it also works on
    /// a migration's snapshot model, where entity CLR types are not resolvable. Fails loudly instead of silently doing nothing.
    /// </summary>
    public static IReadOnlyList<(string Schema, string Table)> TenantTables(IModel model)
    {
        var tables = model.GetEntityTypes()
            .Where(e => e.FindProperty("TenantId") is not null && e.GetTableName() is not null)
            .Select(e => (e.GetSchema() ?? "public", e.GetTableName()!))
            .OrderBy(t => t.Item2, StringComparer.Ordinal)
            .ToList();

        return tables.Count == 0
            ? throw new InvalidOperationException("No tenant tables found in the model; refusing to continue without row-level security.")
            : tables;
    }

    /// <summary>Use in migrations: <c>migrationBuilder.AddTenantOwnershipForeignKeys(TargetModel);</c></summary>
    public static MigrationBuilder AddTenantOwnershipForeignKeys(this MigrationBuilder migrationBuilder, IModel model)
    {
        foreach (var (schema, table) in TenantTables(model))
        {
            migrationBuilder.Sql(AddForeignKey(schema, table));
        }

        return migrationBuilder;
    }

    /// <summary>
    /// Use in every later migration that creates a tenant table:
    /// <c>migrationBuilder.ProtectTenantTable("app", "new_table");</c> (organization foreign key + forced RLS policy).
    /// The isolation tests fail if a tenant table is left unprotected.
    /// </summary>
    public static MigrationBuilder ProtectTenantTable(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        migrationBuilder.Sql(AddForeignKey(schema, table));
        return migrationBuilder.EnableTenantRls(schema, table);
    }

    /// <summary>Reverse of <see cref="ProtectTenantTable"/>, for a migration's <c>Down()</c>.</summary>
    public static MigrationBuilder UnprotectTenantTable(this MigrationBuilder migrationBuilder, string schema, string table)
    {
        var qualified = $"\"{schema}\".\"{table}\"";
        migrationBuilder.Sql($"DROP POLICY IF EXISTS {RlsSql.PolicyName} ON {qualified};");
        migrationBuilder.Sql($"ALTER TABLE {qualified} NO FORCE ROW LEVEL SECURITY;");
        migrationBuilder.Sql($"ALTER TABLE {qualified} DISABLE ROW LEVEL SECURITY;");
        migrationBuilder.Sql($"ALTER TABLE {qualified} DROP CONSTRAINT IF EXISTS \"{ConstraintName(table)}\";");
        return migrationBuilder;
    }
}
