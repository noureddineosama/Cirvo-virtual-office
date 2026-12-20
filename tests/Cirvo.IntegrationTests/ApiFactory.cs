using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace Cirvo.IntegrationTests;

/// <summary>
/// The real API host against a real PostgreSQL 17 (roles and EF migrations applied as the owner role via
/// <see cref="DatabaseSetup.PrepareAsync"/>), running as the low-privilege <c>cirvo_app</c> role exactly like production. Needs Docker.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string SigningKey = "integration-tests-signing-key-0123456789-abcdef";
    public static readonly Guid TenantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid TenantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("cirvo").WithUsername("cirvo_owner").WithPassword("cirvo_owner_dev").Build();

    private readonly RedisContainer _redis = new RedisBuilder("redis:7").Build();

    public string RedisConnectionString => _redis.GetConnectionString();

    public string OwnerConnectionString => _postgres.GetConnectionString();

    public string AppConnectionString =>
        new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Username = "cirvo_app", Password = "cirvo_app_dev" }.ConnectionString;

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _redis.StartAsync());
        await DatabaseSetup.PrepareAsync(OwnerConnectionString);
        await DatabaseSetup.SeedOrganizationsAsync(OwnerConnectionString, TenantA, TenantB);
    }

    public new async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
        await _redis.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Postgres", AppConnectionString);
        builder.UseSetting("ConnectionStrings:Redis", RedisConnectionString);
        builder.UseSetting("Jwt:SigningKey", SigningKey);
        builder.UseSetting("Auth:PasswordPepper", "integration-tests-password-pepper-0123456789-abcdef");
        builder.UseSetting("Auth:Argon2MemoryKiB", "4096");
        builder.UseSetting("Auth:Argon2Iterations", "1");
        builder.UseSetting("Auth:LoginRateLimitPerIp", "200");
        builder.UseSetting("Auth:OtpRateLimitPerIp", "200");
        builder.UseSetting("DevTools:Enabled", "true");
        builder.UseSetting("OpenApi:Enabled", "true");
        builder.UseSetting("Hangfire:Server:Enabled", "true");
        builder.UseSetting("Hangfire:DashboardEnabled", "true");

        // Configuration arrays merge by index, so every slot of the default [200,1000,5000,30000] is overridden.
        for (var i = 0; i < 4; i++)
        {
            builder.UseSetting($"Messaging:RetryCooldownsMs:{i}", "20");
        }
    }

    public HttpClient CreateClientFor(Guid tenant, Guid? user = null)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(tenant, user ?? Guid.CreateVersion7()));
        return client;
    }

    public static string CreateToken(Guid tenant, Guid user) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "cirvo",
            Audience = "cirvo-api",
            Claims = new Dictionary<string, object> { ["sub"] = user.ToString(), ["org_id"] = tenant.ToString() },
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256),
        });
}
