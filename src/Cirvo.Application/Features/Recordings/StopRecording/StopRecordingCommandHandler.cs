using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Recordings;

internal sealed class StopRecordingCommandHandler(
    IRecordingStore store,
    ILiveKitEgressClient egressClient,
    IBackgroundJobs backgroundJobs,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<StopRecordingCommand, RecordingDto>
{
    public async Task<Result<RecordingDto>> Handle(StopRecordingCommand request, CancellationToken cancellationToken)
    {
        var recording = await store.FindRecordingByIdAsync(request.RecordingId, cancellationToken);
        if (recording is null)
        {
            return Error.NotFound(ErrorCodes.Recording.NotFound, "Recording not found.");
        }

        if (recording.Status != RecordingStatus.Recording)
        {
            return Error.Conflict(ErrorCodes.Recording.InvalidState, "Recording is not currently active.");
        }

        if (!string.IsNullOrWhiteSpace(recording.EgressId))
        {
            await egressClient.StopEgressAsync(recording.EgressId, cancellationToken);
        }

        var now = clock.GetUtcNow();
        recording.MarkFinalizing(now);

        if (!string.IsNullOrWhiteSpace(request.TempObjectKey))
        {
            recording.QueueForUpload(
                request.TempObjectKey,
                recording.FileName ?? $"{recording.Id.Value:N}.mp4",
                request.SizeBytes ?? 0L,
                now);
        }

        auditTrail.Record(
            AuditCategory.Recording,
            "recording.stopped",
            "Recording",
            recording.Id.Value.ToString(),
            afterJson: System.Text.Json.JsonSerializer.Serialize(new { Status = recording.Status.ToString(), recording.DurationSeconds }));

        await store.SaveChangesAsync(cancellationToken);

        if (recording.Status == RecordingStatus.Queued)
        {
            backgroundJobs.Enqueue<IRecordingUploadProcessor>(p => p.ProcessAsync(recording.Id, CancellationToken.None));
        }

        return RecordingMapper.ToDto(recording);
    }
}
