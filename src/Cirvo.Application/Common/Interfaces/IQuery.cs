using Cirvo.Domain.Results;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Read-only use case. Never loads aggregates; projects straight to DTOs.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
