namespace Cirvo.Application.Common.Interfaces;

/// <summary>Carries the correlation id for logs, outbox headers and jobs.</summary>
public interface ICorrelationContext
{
    string CorrelationId { get; set; }
}
