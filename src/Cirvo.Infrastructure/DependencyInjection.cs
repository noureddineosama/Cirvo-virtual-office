using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Infrastructure.Billing;
using Cirvo.Infrastructure.Caching;
using Cirvo.Infrastructure.DataProtection;
using Cirvo.Infrastructure.Dispatching;
using Cirvo.Infrastructure.Email;
using Cirvo.Infrastructure.Idempotency;
using Cirvo.Infrastructure.Identity;
using Cirvo.Infrastructure.Jobs;
using Cirvo.Infrastructure.Messaging;
using Cirvo.Infrastructure.Notifications;
using Cirvo.Infrastructure.Persistence.Context;
using Cirvo.Infrastructure.Persistence.Interceptors;
using Cirvo.Infrastructure.Realtime;
using Cirvo.Infrastructure.Recordings;
using Cirvo.Infrastructure.Redis;
using Cirvo.Infrastructure.Repositories;
using Cirvo.Infrastructure.Sms;
using Cirvo.Infrastructure.Storage;
using Cirvo.Infrastructure.Tenancy;
using Cirvo.Infrastructure.Time;
using Cirvo.Infrastructure.Webhooks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.FeatureManagement;
using NodaTime;

namespace Cirvo.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Composition root of the infrastructure layer. Each concern registers itself in its own method below.
    /// The API host fills the scoped <see cref="ISettableCurrentUser"/> from the validated token.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is not configured.");

        return services
            .AddCqrsDispatching()
            .AddClockAndTimeZones()
            .AddTenancyAndRequestContext()
            .AddIdentityAndSms(configuration)
            .AddPersistence(connectionString)
            .AddCaching(configuration)
            .AddBackgroundJobs(configuration, connectionString)
            .AddWebhooks()
            .AddMessaging(configuration, connectionString)
            .AddRealtimeAndMedia(configuration)
            .AddRecordingsAndDrive(configuration)
            .AddBillingAndEntitlements()
            .AddFeatureFlags()
            .AddCirvoDataProtection(connectionString);
    }

    private static IServiceCollection AddCqrsDispatching(this IServiceCollection services)
    {
        services.AddScoped<ISender, Sender>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        return services;
    }

    private static IServiceCollection AddClockAndTimeZones(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IDateTimeZoneProvider>(DateTimeZoneProviders.Tzdb);
        services.AddSingleton<ITimeZoneConverter, NodaTimeZoneConverter>();
        return services;
    }

    private static IServiceCollection AddTenancyAndRequestContext(this IServiceCollection services)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ITenantContextAccessor>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ICorrelationContext, CorrelationContext>();
        services.AddScoped<IIdempotencyKeyAccessor, IdempotencyKeyAccessor>();
        services.AddScoped<CurrentUser>();
        services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUser>());
        services.AddScoped<ISettableCurrentUser>(sp => sp.GetRequiredService<CurrentUser>());
        services.TryAddScoped<IPermissionEvaluator, ClaimsPermissionEvaluator>();
        return services;
    }

    private static IServiceCollection AddIdentityAndSms(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AuthPolicySettings>(configuration.GetSection(AuthPolicySettings.SectionName));
        services.Configure<AuthCryptoOptions>(configuration.GetSection(AuthCryptoOptions.SectionName));
        services.Configure<SmsOptions>(configuration.GetSection(SmsOptions.SectionName));

        services.AddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.AddSingleton<IPhoneNumberParser, LibPhoneNumberParser>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthStore, EfAuthStore>();
        services.AddScoped<ISessionValidator, RedisSessionValidator>();
        services.AddScoped<IResetTokenStore, RedisResetTokenStore>();

        services.AddSingleton<IDevOtpStore, InMemoryDevOtpStore>();
        services.TryAddSingleton<ISmsTransport, FakeSmsTransport>();
        services.AddSingleton<ISmsSender, GuardedSmsSender>();
        services.TryAddSingleton<IEmailSender, FakeEmailSender>();
        return services;
    }

    private static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
    {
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
        services.AddScoped<IAuditTrail, EfAuditTrail>();
        services.AddScoped<IWebhookStore, EfWebhookStore>();
        services.AddScoped<IPingReadService, PingReadService>();
        services.AddScoped<RbacSeeder>();
        services.AddScoped<IPlatformStore, EfPlatformStore>();
        services.AddScoped<ITenancyStore, EfTenancyStore>();
        services.AddScoped<IWorkspaceStore, EfWorkspaceStore>();
        services.AddScoped<ISchedulingStore, EfSchedulingStore>();
        services.AddScoped<IAttendanceStore, EfAttendanceStore>();
        services.AddScoped<IReportingStore, EfReportingStore>();
        services.AddScoped<INotificationStore, EfNotificationStore>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddSingleton<IExportStorage, LocalSignedExportStorage>();
        services.AddSingleton<IHeartbeatStream, RedisHeartbeatStream>();
        services.AddScoped<ExpireInvitationsJob>();
        services.AddScoped<ScheduleSessionGeneratorJob>();
        services.AddScoped<FinalizeAttendanceJob>();
        services.AddScoped<HeartbeatBatchConsumerJob>();
        services.AddScoped<RefreshReportingSummariesJob>();
        services.AddScoped<SendScheduledSummariesJob>();

        services.AddDbContext<PlatformDbContext>(o => o
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "platform"))
            .UseSnakeCaseNamingConvention());
        services.AddScoped<IIdempotencyStore, EfIdempotencyStore>();
        return services;
    }

    private static IServiceCollection AddCaching(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCirvoRedis(configuration);
        services.AddHybridCache();
        services.AddSingleton<IQueryCache, HybridQueryCache>();
        return services;
    }

    private static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration configuration, string connectionString)
    {
        services.AddCirvoHangfire(connectionString);
        if (configuration.ServerEnabled())
        {
            // One host, one Program: the job server runs inside the API process. To scale jobs separately, run more instances of this
            // same app with Hangfire:Server:Enabled=true; to keep an instance HTTP-only, set it to false.
            services.AddCirvoJobServer($"{Environment.MachineName}:{Environment.ProcessId}", configuration.GetValue<int>("Hangfire:Server:WorkerCount"));
        }

        return services;
    }

    private static IServiceCollection AddWebhooks(this IServiceCollection services)
    {
        services.AddScoped<IWebhookInbox, WebhookInbox>();
        return services;
    }

    private static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration, string connectionString)
    {
        services.AddCirvoMessaging(connectionString, configuration);
        return services;
    }

    private static IServiceCollection AddFeatureFlags(this IServiceCollection services)
    {
        services.AddFeatureManagement();
        services.AddScoped<IFeatureGate, FeatureFlags.FeatureGate>();
        return services;
    }

    private static IServiceCollection AddRealtimeAndMedia(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<LiveKitOptions>(configuration.GetSection(LiveKitOptions.SectionName));
        services.AddSingleton<IRealtimeTicketStore, RedisRealtimeTicketStore>();
        services.AddSingleton<IChatRealtimePublisher, RedisChatRealtimePublisher>();
        services.AddScoped<IMessagingStore, EfMessagingStore>();
        services.TryAddSingleton<IMediaProvider, LiveKitMediaProvider>();
        return services;
    }

    private static IServiceCollection AddRecordingsAndDrive(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GoogleDriveOptions>(configuration.GetSection(GoogleDriveOptions.SectionName));
        services.AddScoped<IRecordingStore, EfRecordingStore>();
        services.AddSingleton<IDriveTokenProtector, DataProtectionDriveTokenProtector>();
        services.AddSingleton<IDriveOAuthStateStore, RedisDriveOAuthStateStore>();
        services.TryAddSingleton<ITempRecordingStorage, LocalTempRecordingStorage>();
        services.TryAddSingleton<ILiveKitEgressClient, FakeLiveKitEgressClient>();
        services.AddHttpClient<IGoogleOAuthService, HttpGoogleOAuthService>();
        services.AddHttpClient<IGoogleDriveClient, HttpGoogleDriveClient>();
        services.AddScoped<IRecordingUploadProcessor, RecordingUploadProcessor>();
        services.AddScoped<RecordingRetentionJob>();
        return services;
    }

    private static IServiceCollection AddBillingAndEntitlements(this IServiceCollection services)
    {
        services.AddScoped<IBillingStore, EfBillingStore>();
        services.AddScoped<IEntitlementService, EntitlementService>();
        services.AddScoped<PlanSeeder>();
        services.TryAddSingleton<IBillingProvider, ManualBillingProvider>();
        services.AddScoped<ExpireTrialsJob>();
        return services;
    }
}
