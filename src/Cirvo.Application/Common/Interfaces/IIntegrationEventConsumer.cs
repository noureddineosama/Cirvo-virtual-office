namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Marker for classes that consume integration events (conventionally a public <c>Handle(TEvent)</c> method). Discovered
/// explicitly by the messaging infrastructure; consumers must be idempotent (the inbox dedupes by message id, not by effect).
/// </summary>
public interface IIntegrationEventConsumer;
