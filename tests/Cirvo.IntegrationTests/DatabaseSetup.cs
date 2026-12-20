using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.IntegrationTests;

internal static class DatabaseSetup
{
    private const string RoleAndSchemaSql = """
        DO $$
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'cirvo_app') THEN
                CREATE ROLE cirvo_app LOGIN PASSWORD 'cirvo_app_dev' NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS;
            END IF;
        END
        $$;
        GRANT CONNECT ON DATABASE cirvo TO cirvo_app;
        GRANT USAGE ON SCHEMA public TO cirvo_app;
        CREATE SCHEMA IF NOT EXISTS app AUTHORIZATION cirvo_owner;
        CREATE SCHEMA IF NOT EXISTS platform AUTHORIZATION cirvo_owner;
        GRANT USAGE ON SCHEMA app, platform TO cirvo_app;
        ALTER DEFAULT PRIVILEGES FOR ROLE cirvo_owner IN SCHEMA app GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO cirvo_app;
        ALTER DEFAULT PRIVILEGES FOR ROLE cirvo_owner IN SCHEMA platform GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO cirvo_app;
        CREATE SCHEMA IF NOT EXISTS messaging AUTHORIZATION cirvo_app;
        CREATE SCHEMA IF NOT EXISTS hangfire AUTHORIZATION cirvo_app;
        CREATE SCHEMA IF NOT EXISTS dataprotection AUTHORIZATION cirvo_app;
        """;

    /// <summary>Applies the low-privilege test role and EF Core migrations against the Testcontainers PostgreSQL instance.</summary>
    public static async Task PrepareAsync(string ownerConnectionString)
    {
        await using (var connection = new NpgsqlConnection(ownerConnectionString))
        {
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(RoleAndSchemaSql, connection);
            await command.ExecuteNonQueryAsync();
        }

        var appOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ownerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using (var appContext = new AppDbContext(appOptions, new NoTenant()))
        {
            await appContext.Database.MigrateAsync();
        }

        var platformOptions = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(ownerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "platform"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var platformContext = new PlatformDbContext(platformOptions);
        await platformContext.Database.MigrateAsync();
    }

    public static async Task SeedOrganizationsAsync(string ownerConnectionString, params Guid[] organizations)
    {
        await using var connection = new NpgsqlConnection(ownerConnectionString);
        await connection.OpenAsync();
        foreach (var id in organizations)
        {
            await using var command = new NpgsqlCommand(
                "INSERT INTO app.organizations (id,name,slug,status,time_zone_id,language,week_starts_on,settings_json,created_at) VALUES (@id,@name,@slug,'Active','UTC','en',6,'{}',now())",
                connection);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("name", $"Org {id.ToString()[..4]}");
            command.Parameters.AddWithValue("slug", $"org-{id.ToString()[..4]}");
            await command.ExecuteNonQueryAsync();
        }
    }

    public static async Task<long> ScalarAsync(string connectionString, Guid? tenant, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        if (tenant is { } t)
        {
            await using var set = new NpgsqlCommand("SELECT set_config('app.tenant_id', @t, true)", connection, transaction);
            set.Parameters.AddWithValue("t", t.ToString());
            await set.ExecuteNonQueryAsync();
        }

        await using var command = new NpgsqlCommand(sql, connection, transaction);
        var value = (long)(await command.ExecuteScalarAsync())!;
        await transaction.CommitAsync();
        return value;
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException();
    }
}
