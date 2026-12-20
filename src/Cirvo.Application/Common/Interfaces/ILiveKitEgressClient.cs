using Cirvo.Domain.Common.Identifiers;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>LiveKit Egress control boundary for starting and stopping room composite recordings.</summary>
public interface ILiveKitEgressClient
{
    Task<string> StartRoomCompositeEgressAsync(string roomName, string outputObjectKey, CancellationToken cancellationToken = default);

    Task StopEgressAsync(string egressId, CancellationToken cancellationToken = default);
}

/// <summary>Executes one resumable upload attempt for a queued/retrying recording.</summary>
public interface IRecordingUploadProcessor
{
    Task ProcessAsync(RecordingId recordingId, CancellationToken cancellationToken = default);
}
