using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>
/// Redis stream port for high-volume heartbeat ingestion (World Server → Redis Stream → batch consumer → intervals).
/// </summary>
public interface IHeartbeatStream
{
    Task EnqueueAsync(HeartbeatStreamMessage message, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HeartbeatStreamRecord>> ReadBatchAsync(int maxCount = 200, CancellationToken cancellationToken = default);

    Task AcknowledgeAsync(IReadOnlyList<string> streamEntryIds, CancellationToken cancellationToken = default);
}
