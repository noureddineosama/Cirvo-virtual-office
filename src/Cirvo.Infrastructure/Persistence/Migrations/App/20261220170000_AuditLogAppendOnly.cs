using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.App;

/// <summary>
/// The audit log is append-only: the application role keeps SELECT and INSERT but loses UPDATE and DELETE, so a compromised
/// application cannot rewrite history. (The default privileges of <c>cirvo_owner</c> grant all four on every new table.)
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261220170000_AuditLogAppendOnly")]
public partial class _20261220170000_AuditLogAppendOnly : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""REVOKE UPDATE, DELETE, TRUNCATE ON "app"."audit_logs" FROM cirvo_app;""");

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""GRANT UPDATE, DELETE ON "app"."audit_logs" TO cirvo_app;""");
}
