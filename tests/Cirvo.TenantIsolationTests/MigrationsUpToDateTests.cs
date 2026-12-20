using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.TenantIsolationTests;

public class MigrationsUpToDateTests
{
    [Fact]
    public void Entity_model_has_no_changes_missing_from_migrations()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model-only", npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        using var context = new AppDbContext(options, new NoTenant());

        context.Database.HasPendingModelChanges().Should().BeFalse(
            "run `dotnet ef migrations add <Name> --context AppDbContext` (see deploy/migrate.ps1) after changing entities or mappings");
    }

    private sealed class NoTenant : ITenantContext
    {
        public bool IsResolved => false;

        public TenantId? TenantId => null;

        public TenantId RequireTenantId() => throw new InvalidOperationException();
    }
}
