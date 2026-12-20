using Cirvo.Infrastructure.Persistence.Rls;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.App;

/// <summary>
/// Database-level multi-tenancy (defense in depth behind the EF query filter): for every table that has a <c>tenant_id</c>,
/// adds the foreign key to <c>organizations</c> and enables <b>forced</b> row-level security with the <c>tenant_isolation</c>
/// policy. With no tenant set the policy yields zero rows (fail closed). The table list is taken from this migration's own
/// model snapshot, so it never changes retroactively.
/// </summary>
public partial class _20261220155411_ApplyTenantIsolation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var (schema, table) in TenantOwnershipSql.TenantTables(TargetModel))
        {
            migrationBuilder.ProtectTenantTable(schema, table);
        }
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var (schema, table) in TenantOwnershipSql.TenantTables(TargetModel))
        {
            migrationBuilder.UnprotectTenantTable(schema, table);
        }
    }
}
