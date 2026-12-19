using Cirvo.Domain.Results;

namespace Cirvo.Application.Messaging;

public interface IRequest<out TResponse>;

/// <summary>State-changing use case with no payload.</summary>
public interface ICommand : IRequest<Result>;

/// <summary>State-changing use case returning a payload.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>Read-only use case. Never loads aggregates; projects straight to DTOs.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;

public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}

/// <summary>Single entry point controllers use to run commands and queries through the pipeline.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}

public interface IDomainEventHandler<in TEvent>
    where TEvent : Cirvo.Domain.Primitives.IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<Cirvo.Domain.Primitives.IDomainEvent> domainEvents, CancellationToken cancellationToken);
}
