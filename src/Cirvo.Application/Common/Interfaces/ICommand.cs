using Cirvo.Domain.Results;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>State-changing use case with no payload.</summary>
public interface ICommand : IRequest<Result>;

/// <summary>State-changing use case returning a payload.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;
