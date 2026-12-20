using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Pings;
using JasperFx.CodeGeneration;
using JasperFx.CodeGeneration.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.ErrorHandling;
using Wolverine.Postgresql;

namespace Cirvo.Infrastructure.Messaging;

public static class MessagingSetup
{
    public const string Schema = "messaging";

    /// <summary>Module queues (one durable local queue each, roadmap Phase 1). Events are routed to them by name as modules ship.</summary>
    public static readonly string[] ModuleQueues = ["diagnostics", "attendance", "reporting", "recordings", "billing", "audit", "notifications"];

    /// <summary>
    /// Wolverine owns integration events only (ADR-006): transactional outbox + inbox on PostgreSQL, durable local queues,
    /// retries with back-off, dead-letter queue. Commands and queries stay on our own CQRS pipeline.
    /// </summary>
    internal static IServiceCollection AddCirvoMessaging(this IServiceCollection services, string connectionString, IConfiguration configuration)
    {
        var cooldowns = (configuration.GetSection("Messaging:RetryCooldownsMs").Get<int[]>() is { Length: > 0 } configured ? configured : [200, 1000, 5000, 30000])
            .Select(ms => TimeSpan.FromMilliseconds(ms)).ToArray();

        services.AddWolverine(options =>
        {
            options.ServiceName = "cirvo";

            // Compile handler code in memory (no generated files written into Cirvo.Api; safe on read-only container filesystems).
            options.CodeGeneration.TypeLoadMode = TypeLoadMode.Dynamic;
            options.PersistMessagesWithPostgresql(connectionString, Schema);
            options.UseEntityFrameworkCoreTransactions();

            // Our handlers resolve some services through factory registrations (tenant context, current user); that is expected.
            options.ServiceLocationPolicy = ServiceLocationPolicy.AllowedButWarn;

            // Transactions stay owned by our TransactionBehavior: Wolverine must not open its own around handlers.
            options.Policies.UseDurableLocalQueues();
            options.Policies.UseDurableInboxOnAllListeners();
            options.Policies.UseDurableOutboxOnAllSendingEndpoints();
            options.Policies.AddMiddleware(typeof(TenantMessageMiddleware));

            // Only explicit consumers are handlers: our own command/query handlers must never be picked up by convention.
            options.Discovery.DisableConventionalDiscovery();
            foreach (var consumer in typeof(IIntegrationEventConsumer).Assembly.GetTypes()
                         .Where(t => t is { IsClass: true, IsAbstract: false, IsPublic: true } && typeof(IIntegrationEventConsumer).IsAssignableFrom(t)))
            {
                options.Discovery.IncludeType(consumer);
            }

            foreach (var queue in ModuleQueues)
            {
                options.LocalQueue(queue).UseDurableInbox();
            }

            options.PublishMessage<PingRecordedIntegrationEvent>().ToLocalQueue("diagnostics");

            // Back-off, then the durable dead-letter queue (replayable from the database).
            options.OnAnyException()
                .RetryWithCooldown(cooldowns)
                .Then.MoveToErrorQueue();
        });

        services.AddScoped<IIntegrationEventPublisher, WolverineIntegrationEventPublisher>();
        return services;
    }
}
