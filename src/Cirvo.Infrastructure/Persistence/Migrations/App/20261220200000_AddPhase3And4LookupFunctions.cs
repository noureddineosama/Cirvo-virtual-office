using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cirvo.Infrastructure.Persistence.Migrations.App;

/// <summary>
/// Narrow SECURITY DEFINER functions owned by <c>cirvo_owner</c> for anonymous token-hash lookups
/// (invitations and access links) and atomic concurrency-safe link cap consumption.
/// </summary>
[DbContext(typeof(AppDbContext))]
[Migration("20261220200000_AddPhase3And4LookupFunctions")]
public partial class _20261220200000_AddPhase3And4LookupFunctions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""
            CREATE OR REPLACE FUNCTION app.get_invitation_by_token_hash(p_token_hash text)
            RETURNS TABLE (
                tenant_id uuid,
                invitation_id uuid,
                phone_e164 text,
                team_id uuid,
                role_id uuid,
                status text,
                expires_at timestamptz
            )
            LANGUAGE sql
            STABLE
            SECURITY DEFINER
            SET search_path = app, pg_temp
            AS $$
                SELECT
                    i.tenant_id,
                    i.id AS invitation_id,
                    i.phone_e164,
                    i.team_id,
                    i.role_id,
                    i.status::text,
                    i.expires_at
                FROM app.invitations i
                WHERE i.token_hash = p_token_hash
                LIMIT 1;
            $$;

            REVOKE ALL ON FUNCTION app.get_invitation_by_token_hash(text) FROM PUBLIC;
            GRANT EXECUTE ON FUNCTION app.get_invitation_by_token_hash(text) TO cirvo_app;

            CREATE OR REPLACE FUNCTION app.get_access_link_by_token_hash(p_token_hash text)
            RETURNS TABLE (
                tenant_id uuid,
                link_id uuid,
                link_type text,
                workspace_id uuid,
                room_id uuid,
                expires_at timestamptz,
                max_uses integer,
                use_count integer,
                host_approval_required boolean,
                allow_microphone boolean,
                allow_camera boolean,
                allow_screen_share boolean,
                allow_chat boolean,
                bound_user_id uuid,
                used_at timestamptz,
                revoked_at timestamptz
            )
            LANGUAGE sql
            STABLE
            SECURITY DEFINER
            SET search_path = app, pg_temp
            AS $$
                SELECT
                    l.tenant_id,
                    l.id AS link_id,
                    l.type::text AS link_type,
                    l.workspace_id,
                    l.room_id,
                    l.expires_at,
                    l.max_uses,
                    l.use_count,
                    l.host_approval_required,
                    l.allow_microphone,
                    l.allow_camera,
                    l.allow_screen_share,
                    l.allow_chat,
                    l.bound_user_id,
                    l.used_at,
                    l.revoked_at
                FROM app.access_links l
                WHERE l.token_hash = p_token_hash
                LIMIT 1;
            $$;

            REVOKE ALL ON FUNCTION app.get_access_link_by_token_hash(text) FROM PUBLIC;
            GRANT EXECUTE ON FUNCTION app.get_access_link_by_token_hash(text) TO cirvo_app;

            CREATE OR REPLACE FUNCTION app.consume_access_link_atomically(
                p_tenant_id uuid,
                p_link_id uuid,
                p_now timestamptz)
            RETURNS boolean
            LANGUAGE plpgsql
            VOLATILE
            SECURITY DEFINER
            SET search_path = app, pg_temp
            AS $$
            DECLARE
                v_updated integer;
            BEGIN
                UPDATE app.access_links
                SET use_count = use_count + 1,
                    used_at = CASE
                        WHEN type = 'PasswordlessAccess' OR (max_uses IS NOT NULL AND use_count + 1 >= max_uses) THEN p_now
                        ELSE used_at
                    END
                WHERE tenant_id = p_tenant_id
                  AND id = p_link_id
                  AND revoked_at IS NULL
                  AND expires_at > p_now
                  AND (max_uses IS NULL OR use_count < max_uses)
                  AND NOT (type = 'PasswordlessAccess' AND used_at IS NOT NULL);

                GET DIAGNOSTICS v_updated = ROW_COUNT;
                RETURN v_updated = 1;
            END;
            $$;

            REVOKE ALL ON FUNCTION app.consume_access_link_atomically(uuid, uuid, timestamptz) FROM PUBLIC;
            GRANT EXECUTE ON FUNCTION app.consume_access_link_atomically(uuid, uuid, timestamptz) TO cirvo_app;
            """);

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""
            DROP FUNCTION IF EXISTS app.consume_access_link_atomically(uuid, uuid, timestamptz);
            DROP FUNCTION IF EXISTS app.get_access_link_by_token_hash(text);
            DROP FUNCTION IF EXISTS app.get_invitation_by_token_hash(text);
            """);
}
