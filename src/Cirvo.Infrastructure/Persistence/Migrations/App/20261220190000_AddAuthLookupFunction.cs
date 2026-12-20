using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.App;

/// <summary>
/// Narrow SECURITY DEFINER function owned by <c>cirvo_owner</c> that resolves a user's single active organization membership
/// and idle-timeout policy during anonymous authentication (before <c>app.tenant_id</c> can be set). Keeps <c>cirvo_app</c>
/// strictly subject to FORCE ROW LEVEL SECURITY on every tenant table.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261220190000_AddAuthLookupFunction")]
public partial class _20261220190000_AddAuthLookupFunction : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app.get_active_membership_for_user(p_user_id uuid)
            RETURNS TABLE (
                tenant_id uuid,
                member_id uuid,
                role_id uuid,
                membership_status text,
                session_timeout_minutes integer
            )
            LANGUAGE sql
            STABLE
            SECURITY DEFINER
            SET search_path = app, pg_temp
            AS $$
                SELECT
                    m.tenant_id,
                    m.id AS member_id,
                    m.role_id,
                    m.status::text AS membership_status,
                    COALESCE(p.session_timeout_minutes, 30) AS session_timeout_minutes
                FROM app.organization_members m
                LEFT JOIN app.organization_policies p ON p.tenant_id = m.tenant_id
                WHERE m.user_id = p_user_id
                  AND m.status <> 'Removed'
                LIMIT 1;
            $$;

            REVOKE ALL ON FUNCTION app.get_active_membership_for_user(uuid) FROM PUBLIC;
            GRANT EXECUTE ON FUNCTION app.get_active_membership_for_user(uuid) TO cirvo_app;
            """);

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""DROP FUNCTION IF EXISTS app.get_active_membership_for_user(uuid);""");
}
