using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Attendance;

public sealed record IngestAttendanceEventRequest(
    Guid EventId,
    Guid SessionId,
    Guid MemberId,
    AttendanceEventType Type,
    DateTimeOffset? ClientReportedAt = null,
    string? ConnectionId = null,
    DateTimeOffset? ServerTimestampOverride = null);

public sealed record RecalculateAttendanceRequest(DateTimeOffset? AsOfUtc = null);

public sealed record AdjustAttendanceRequest(AttendanceStatus NewStatus, string Reason);

public sealed record RequestCorrectionRequest(AttendanceStatus RequestedStatus, string Reason);

public sealed record ReviewCorrectionRequest(bool Approve, string? ReviewNote = null);
