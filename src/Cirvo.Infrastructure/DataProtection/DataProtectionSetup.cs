using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.DataProtection;

internal static class DataProtectionSetup
{
    /// <summary>One shared, persisted key ring under a fixed application name (roadmap Phase 1: needed for encrypted tokens).</summary>
    public static IServiceCollection AddCirvoDataProtection(this IServiceCollection services, string connectionString)
    {
        services.AddDataProtection().SetApplicationName("cirvo");
        services.AddSingleton<IConfigureOptions<KeyManagementOptions>>(_ =>
            new ConfigureOptions<KeyManagementOptions>(o => o.XmlRepository = new PostgresXmlRepository(connectionString)));
        return services;
    }
}
