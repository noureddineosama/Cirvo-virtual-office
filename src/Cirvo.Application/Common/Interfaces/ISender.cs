namespace Cirvo.Application.Common.Interfaces;

/// <summary>Single entry point controllers use to run commands and queries through the pipeline.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
