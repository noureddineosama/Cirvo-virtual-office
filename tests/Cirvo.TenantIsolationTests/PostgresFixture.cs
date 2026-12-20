using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Cirvo.TenantIsolationTests;

/// <summary>
/// A real PostgreSQL 17 with the low-privilege <c>cirvo_app</c> role and EF Core migrations applied as the owner role.
/// Tests then connect as <c>cirvo_app</c> exactly like the API does. Requires Docker.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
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

    public static readonly Guid TenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid TenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("cirvo")
        .WithUsername("cirvo_owner")
        .WithPassword("cirvo_owner_dev")
        .Build();

    public string OwnerConnectionString => _container.GetConnectionString();

    public string AppConnectionString =>
        new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Username = "cirvo_app", Password = "cirvo_app_dev" }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using (var connection = new NpgsqlConnection(OwnerConnectionString))
        {
            await connection.OpenAsync();
            await using var command = new NpgsqlCommand(RoleAndSchemaSql, connection);
            await command.ExecuteNonQueryAsync();
        }

        var appOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(OwnerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using (var appContext = new AppDbContext(appOptions, new NoTenant()))
        {
            await appContext.Database.MigrateAsync();
        }

        var platformOptions = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(OwnerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "platform"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using (var platformContext = new PlatformDbContext(platformOptions))
        {
            await platformContext.Database.MigrateAsync();
        }

        await SeedAsync();
    }

    public async ValueTask DisposeAsync() => await _container.DisposeAsync();

    public async Task<NpgsqlConnection> OpenAppConnectionAsync()
    {
        var connection = new NpgsqlConnection(AppConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    public async Task<NpgsqlConnection> OpenOwnerConnectionAsync()
    {
        var connection = new NpgsqlConnection(OwnerConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    private async Task SeedAsync()
    {
        await using var connection = await OpenOwnerConnectionAsync();
        foreach (var (id, name) in new[] { (TenantA, "Org A"), (TenantB, "Org B") })
        {
            await Exec(connection, $"INSERT INTO app.organizations (id,name,slug,status,time_zone_id,language,week_starts_on,settings_json,created_at) VALUES ('{id}','{name}','{name.Replace(' ', '-')}','Active','UTC','en',6,'{{}}',now())");
            await InTenant(connection, id, $"INSERT INTO app.teams (tenant_id,id,name,created_at) VALUES ('{id}','{Guid.CreateVersion7()}','{name} team',now())");
        }
    }

    public static async Task InTenant(NpgsqlConnection connection, Guid tenant, string sql)
    {
        await using var transaction = await connection.BeginTransactionAsync();
        await Exec(connection, $"SELECT set_config('app.tenant_id','{tenant}',true)");
        await Exec(connection, sql);
        await transaction.CommitAsync();
    }

    public static async Task Exec(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException();
    }
}
