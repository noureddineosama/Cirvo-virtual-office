using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Cirvo.IntegrationTests;

public class DataProtectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_data_protection_key_ring_is_persisted_in_postgres_and_survives_a_new_provider()
    {
        var protector = factory.Services.GetRequiredService<IDataProtectionProvider>().CreateProtector("phase-1-test");
        var payload = protector.Protect("secret");

        await using var connection = new NpgsqlConnection(factory.AppConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var count = new NpgsqlCommand("SELECT count(*) FROM dataprotection.keys", connection);
        ((long)(await count.ExecuteScalarAsync(TestContext.Current.CancellationToken))!).Should().BeGreaterThan(0);

        // A second host instance (new provider, same database) reads what the first one protected.
        await using var second = factory.WithWebHostBuilder(_ => { });
        second.Services.GetRequiredService<IDataProtectionProvider>().CreateProtector("phase-1-test").Unprotect(payload).Should().Be("secret");
    }
}
