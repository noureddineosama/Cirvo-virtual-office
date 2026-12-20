using FluentAssertions;
using Npgsql;

namespace Cirvo.TenantIsolationTests;

/// <summary>Proves the database itself isolates tenants, independent of any application code (roadmap sections 4 and 11.3).</summary>
public class RowLevelSecurityTests(PostgresFixture db) : IClassFixture<PostgresFixture>
{
    private static async Task<long> CountAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    private static async Task<T> InTenantAsync<T>(NpgsqlConnection connection, Guid tenant, Func<Task<T>> action)
    {
        await using var transaction = await connection.BeginTransactionAsync();
        await PostgresFixture.Exec(connection, $"SELECT set_config('app.tenant_id','{tenant}',true)");
        var result = await action();
        await transaction.RollbackAsync();
        return result;
    }

    [Fact]
    public async Task App_role_is_not_privileged()
    {
        await using var connection = await db.OpenOwnerConnectionAsync();
        await using var command = new NpgsqlCommand("SELECT rolsuper, rolbypassrls, rolcreaterole FROM pg_roles WHERE rolname = 'cirvo_app'", connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        (await reader.ReadAsync(TestContext.Current.CancellationToken)).Should().BeTrue();
        reader.GetBoolean(0).Should().BeFalse("the app role must not be a superuser");
        reader.GetBoolean(1).Should().BeFalse("the app role must not bypass row-level security");
        reader.GetBoolean(2).Should().BeFalse();
    }

    [Fact]
    public async Task Every_table_with_a_tenant_id_has_forced_rls_a_policy_and_an_organization_foreign_key()
    {
        await using var connection = await db.OpenOwnerConnectionAsync();
        const string tenantTables = "SELECT c.oid, c.relname, c.relrowsecurity, c.relforcerowsecurity FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace " +
                                    "JOIN pg_attribute a ON a.attrelid = c.oid AND a.attname = 'tenant_id' AND NOT a.attisdropped WHERE n.nspname = 'app' AND c.relkind = 'r'";

        var total = await CountAsync(connection, $"SELECT count(*) FROM ({tenantTables}) t");
        total.Should().BeGreaterThan(40, "all tenant-owned tables must be detected");

        (await CountAsync(connection, $"SELECT count(*) FROM ({tenantTables}) t WHERE NOT (t.relrowsecurity AND t.relforcerowsecurity)"))
            .Should().Be(0, "every tenant table needs ENABLE and FORCE ROW LEVEL SECURITY");
        (await CountAsync(connection, $"SELECT count(*) FROM ({tenantTables}) t WHERE NOT EXISTS (SELECT 1 FROM pg_policies p WHERE p.schemaname = 'app' AND p.tablename = t.relname AND p.policyname = 'tenant_isolation')"))
            .Should().Be(0, "every tenant table needs the tenant_isolation policy");
        (await CountAsync(connection, $"SELECT count(*) FROM ({tenantTables}) t WHERE NOT EXISTS (SELECT 1 FROM pg_constraint k WHERE k.conrelid = t.oid AND k.contype = 'f' AND k.confrelid = 'app.organizations'::regclass)"))
            .Should().Be(0, "every tenant table must reference organizations(id)");
    }

    [Fact]
    public async Task A_tenant_sees_only_its_own_rows()
    {
        await using var connection = await db.OpenAppConnectionAsync();
        (await InTenantAsync(connection, PostgresFixture.TenantA, () => CountAsync(connection, "SELECT count(*) FROM app.teams"))).Should().Be(1);
        (await InTenantAsync(connection, PostgresFixture.TenantB, () => CountAsync(connection, "SELECT count(*) FROM app.teams WHERE name = 'Org A team'"))).Should().Be(0);
    }

    [Fact]
    public async Task Without_a_tenant_nothing_is_visible()
    {
        await using var connection = await db.OpenAppConnectionAsync();
        (await CountAsync(connection, "SELECT count(*) FROM app.teams")).Should().Be(0, "no tenant set means fail closed");
    }

    [Fact]
    public async Task Writing_a_row_for_another_tenant_is_rejected()
    {
        await using var connection = await db.OpenAppConnectionAsync();
        var act = () => InTenantAsync(connection, PostgresFixture.TenantA, async () =>
        {
            await PostgresFixture.Exec(connection, $"INSERT INTO app.teams (tenant_id,id,name,created_at) VALUES ('{PostgresFixture.TenantB}','{Guid.CreateVersion7()}','Evil',now())");
            return 0;
        });

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501", "row-level security violations are reported as insufficient_privilege");
    }

    [Fact]
    public async Task Updating_another_tenants_rows_affects_nothing()
    {
        await using var connection = await db.OpenAppConnectionAsync();
        var affected = await InTenantAsync(connection, PostgresFixture.TenantA, async () =>
        {
            await using var command = new NpgsqlCommand("UPDATE app.teams SET name = 'hacked' WHERE name = 'Org B team'", connection);
            return await command.ExecuteNonQueryAsync();
        });

        affected.Should().Be(0);
    }

    [Fact]
    public async Task A_row_cannot_reference_another_tenants_row()
    {
        await using var ownerConnection = await db.OpenOwnerConnectionAsync();
        var memberA = Guid.CreateVersion7();
        await using var app = await db.OpenAppConnectionAsync();

        // A team in B, then a team_member in A pointing at B's team: the composite foreign key must reject it.
        var teamB = Guid.CreateVersion7();
        await PostgresFixture.InTenant(ownerConnection, PostgresFixture.TenantB, $"INSERT INTO app.teams (tenant_id,id,name,created_at) VALUES ('{PostgresFixture.TenantB}','{teamB}','B2',now())");

        var act = () => InTenantAsync(app, PostgresFixture.TenantA, async () =>
        {
            await PostgresFixture.Exec(app, $"INSERT INTO app.team_members (tenant_id,id,team_id,member_id,joined_at,created_at) VALUES ('{PostgresFixture.TenantA}','{Guid.CreateVersion7()}','{teamB}','{memberA}',now(),now())");
            return 0;
        });

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("23503", "foreign_key_violation");
    }

    [Fact]
    public async Task Audit_log_cannot_be_updated_or_deleted_by_the_app_role()
    {
        await using var connection = await db.OpenAppConnectionAsync();
        var act = () => InTenantAsync(connection, PostgresFixture.TenantA, async () =>
        {
            await PostgresFixture.Exec(connection, "UPDATE app.audit_logs SET action = 'tampered'");
            return 0;
        });

        (await act.Should().ThrowAsync<PostgresException>()).Which.SqlState.Should().Be("42501");
    }
}
