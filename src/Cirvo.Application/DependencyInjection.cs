using System.Reflection;
using Cirvo.Application.Behaviors;
using Cirvo.Application.Common.Errors;
using Cirvo.Application.Common.Interfaces;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the pipeline behaviors, all handlers and validators of this assembly.
    /// The <see cref="ISender"/> and <see cref="IDomainEventDispatcher"/> implementations are registered by the infrastructure layer.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IErrorLocalizer, ErrorLocalizer>();

        // Order matters: first registered = outermost. Caching sits OUTSIDE the transaction so a hit never touches the DB.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TenantResolutionBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(FeatureGateBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(IdempotencyBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

        var assembly = Assembly.GetExecutingAssembly();
        foreach (var type in assembly.GetTypes().Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false }))
        {
            foreach (var @interface in type.GetInterfaces().Where(i => i.IsGenericType))
            {
                var definition = @interface.GetGenericTypeDefinition();
                if (definition == typeof(IRequestHandler<,>) || definition == typeof(IDomainEventHandler<>))
                {
                    services.AddScoped(@interface, type);
                }
            }
        }

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        return services;
    }
}
