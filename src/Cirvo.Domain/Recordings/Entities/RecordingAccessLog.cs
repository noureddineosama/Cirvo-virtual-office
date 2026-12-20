using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Recordings.Entities;

/// <summary>Who opened, downloaded, retried or deleted a recording.</summary>
public sealed class RecordingAccessLog : TenantRecord<RecordingAccessLogId>
{
    private RecordingAccessLog()
    {
    }

    public Recording? Recording { get; private set; }

    public RecordingId RecordingId { get; private set; }

    public MemberId MemberId { get; private set; }

    public RecordingAccessAction Action { get; private set; }

    public string? IpAddress { get; private set; }

    public DateTimeOffset AccessedAt { get; private set; }

    public static RecordingAccessLog Log(RecordingId recordingId, MemberId memberId, RecordingAccessAction action, string? ip, DateTimeOffset now) => new()
    {
        Id = RecordingAccessLogId.New(),
        RecordingId = recordingId,
        MemberId = memberId,
        Action = action,
        IpAddress = ip,
        AccessedAt = now,
    };
}
