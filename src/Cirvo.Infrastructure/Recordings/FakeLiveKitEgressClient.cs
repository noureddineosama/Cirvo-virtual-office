using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>Default in-process LiveKit Egress adapter; replace with LiveKit HTTP Egress client in production deployments.</summary>
public sealed class FakeLiveKitEgressClient : ILiveKitEgressClient
{
    public Task<string> StartRoomCompositeEgressAsync(string roomName, string outputObjectKey, CancellationToken cancellationToken = default) =>
        Task.FromResult($"EG_{Guid.CreateVersion7():N}");

    public Task StopEgressAsync(string egressId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
