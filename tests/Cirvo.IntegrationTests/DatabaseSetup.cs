using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.IntegrationTests;

internal static class DatabaseSetup
{
    /// <summary>Production role setup + all EF migrations, applied as the schema-owner role.</summary>
    public static async Task PrepareAsync(string ownerConnectionString)
    {
        await using (var connection = new NpgsqlConnection(ownerConnectionString))
        {
            await connection.OpenAsync();
            await using var roles = new NpgsqlCommand(await File.ReadAllTextAsync(FindRepoFile("deploy", "db", "01-roles.sql")), connection);
            await roles.ExecuteNonQueryAsync();
        }

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(ownerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var context = new AppDbContext(options, new NoTenant());
        await context.Database.MigrateAsync();

        var platform = new DbContextOptionsBuilder<PlatformDbContext>()
            .UseNpgsql(ownerConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "platform"))
            .UseSnakeCaseNamingConvention()
            .Options;
        await using var platformContext = new PlatformDbContext(platform);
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

        throw new FileNotFoundException(Path.Combine(parts));
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException();
    }
}
