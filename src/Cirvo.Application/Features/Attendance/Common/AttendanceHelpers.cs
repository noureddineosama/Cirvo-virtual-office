using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

internal static class AttendanceHelpers
{
    public static AttendancePolicySnapshot ParsePolicySnapshot(ScheduledSession session)
    {
        try
        {
            var parsed = JsonSerializer.Deserialize<AttendancePolicySnapshot>(session.PolicySnapshotJson);
            if (parsed is not null)
            {
                return parsed;
            }
        }
        catch (JsonException)
        {
            // Fall back to defaults + session grace.
        }

        return new AttendancePolicySnapshot(GraceMinutes: session.GraceMinutes);
    }

    public static AttendanceSessionDto ToDto(AttendanceSession a) => new(
        a.Id.Value,
        a.ScheduledSessionId.Value,
        a.MemberId.Value,
        a.Status,
        a.FirstVerifiedJoinAt,
        a.LastLeftAt,
        a.RawLatenessSeconds,
        a.CountedLatenessSeconds,
        a.ConnectedSeconds,
        a.DisconnectedSeconds,
        a.BreakSeconds,
        a.IdleSeconds,
        a.AudioSeconds,
        a.VideoSeconds,
        a.DisconnectCount,
        a.LeftEarlySeconds,
        a.IsFinal,
        a.FinalizesAt,
        a.FinalizedAt);

    public static CorrectionRequestDto ToDto(CorrectionRequest c) => new(
        c.Id.Value,
        c.AttendanceSessionId.Value,
        c.RequesterMemberId.Value,
        c.CurrentStatus,
        c.RequestedStatus,
        c.Reason,
        c.State,
        c.ReviewedByMemberId?.Value,
        c.ReviewedAt,
        c.ReviewNote,
        c.CreatedAt);

    public static AttendanceSignal ToSignal(AttendanceEvent e)
    {
        var audio = false;
        var video = false;
        var idle = false;
        if (!string.IsNullOrWhiteSpace(e.PayloadJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(e.PayloadJson);
                if (doc.RootElement.TryGetProperty("audio", out var a) && a.ValueKind == JsonValueKind.True)
                {
                    audio = true;
                }

                if (doc.RootElement.TryGetProperty("video", out var v) && v.ValueKind == JsonValueKind.True)
                {
                    video = true;
                }

                if (doc.RootElement.TryGetProperty("idle", out var i) && i.ValueKind == JsonValueKind.True)
                {
                    idle = true;
                }
            }
            catch (JsonException)
            {
                // Ignore malformed optional telemetry payload.
            }
        }

        return new AttendanceSignal(e.Id.Value, e.Type, e.OccurredAt, e.ConnectionId, audio, video, idle);
    }
}
