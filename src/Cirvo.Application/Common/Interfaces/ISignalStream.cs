using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Durable signal stream with consumer groups (heartbeats and attendance signals from the World Server, Phase 6/8).
/// At-least-once: a message is redelivered until acknowledged, so consumers must be idempotent (events carry a dedupe id).
/// Streams are per tenant: <c>t:{tenantId}:stream:{name}</c>.
/// </summary>
public interface ISignalStream
{
    Task<string> PublishAsync(TenantId tenant, string stream, IReadOnlyDictionary<string, string> fields, CancellationToken cancellationToken = default);

    Task EnsureGroupAsync(TenantId tenant, string stream, string group, CancellationToken cancellationToken = default);

    /// <summary>Reads new messages for the consumer; pending (unacknowledged) ones of this consumer are returned first.</summary>
    Task<IReadOnlyList<StreamMessage>> ReadAsync(TenantId tenant, string stream, string group, string consumer, int count, CancellationToken cancellationToken = default);

    Task AcknowledgeAsync(TenantId tenant, string stream, string group, IEnumerable<string> messageIds, CancellationToken cancellationToken = default);
}
