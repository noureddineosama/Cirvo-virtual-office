using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Cirvo.TenantIsolationTests;

/// <summary>
/// A real PostgreSQL 17 with the production role setup (<c>deploy/db/01-roles.sql</c>) and the real EF migrations applied as the
/// owner role. Tests then connect as the low-privilege <c>cirvo_app</c> role exactly like the API does.
/// Requires Docker (CI runners have it).
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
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
            await using var roles = new NpgsqlCommand(await File.ReadAllTextAsync(FindRepoFile("deploy", "db", "01-roles.sql")), connection);
            await roles.ExecuteNonQueryAsync();
        }

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(OwnerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var context = new AppDbContext(options, new NoTenant());
        await context.Database.MigrateAsync();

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

    private static string FindRepoFile(params string[] parts)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var candidate = Path.Combine([directory.FullName, .. parts]);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException($"Could not find {Path.Combine(parts)} above {AppContext.BaseDirectory}.");
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException("Migrations run without a tenant.");
    }
}
