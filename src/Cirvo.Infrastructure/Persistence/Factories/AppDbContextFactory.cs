using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cirvo.Infrastructure.Persistence.Factories;

internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(DesignTimeConnection.Value, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        return new AppDbContext(options, new NoTenantContext());
    }
}
