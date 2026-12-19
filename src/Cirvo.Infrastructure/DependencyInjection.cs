using Cirvo.Application.Context;
using Cirvo.Application.Integration;
using Cirvo.Application.Persistence;
using Cirvo.Application.Security;
using Cirvo.Infrastructure.Persistence;
using Cirvo.Infrastructure.Persistence.Interceptors;
using Cirvo.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NodaTime;

namespace Cirvo.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers persistence (single AppDbContext + interceptors), tenant/correlation context, idempotency store,
    /// hybrid cache and the NodaTime tz provider. The API host must register <see cref="ICurrentUser"/>.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is not configured.");

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IDateTimeZoneProvider>(DateTimeZoneProviders.Tzdb);

        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantContextAccessor>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ICorrelationContext, CorrelationContext>();
        services.AddScoped<IIdempotencyKeyAccessor, IdempotencyKeyAccessor>();
        services.TryAddScoped<IPermissionEvaluator, ClaimsPermissionEvaluator>();

        services.AddScoped<AuditableEntityInterceptor>();
        services.AddScoped<TenantInterceptor>();
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<DomainEventsInterceptor>();
        services.AddScoped<RlsTransactionInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(
                sp.GetRequiredService<TenantInterceptor>(),
                sp.GetRequiredService<AuditableEntityInterceptor>(),
                sp.GetRequiredService<SoftDeleteInterceptor>(),
                sp.GetRequiredService<DomainEventsInterceptor>(),
                sp.GetRequiredService<RlsTransactionInterceptor>()));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<Cirvo.Application.Features.Pings.IPingReadService, Persistence.Configurations.PingReadService>();

        services.AddDbContext<PlatformDbContext>(o => o.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());
        services.AddScoped<IIdempotencyStore, EfIdempotencyStore>();

        return services;
    }
}

internal sealed class ClaimsPermissionEvaluator(ICurrentUser currentUser) : IPermissionEvaluator
{
    public ValueTask<bool> HasPermissionAsync(string permission, CancellationToken cancellationToken) =>
        ValueTask.FromResult(currentUser.HasPermission(permission));
}
