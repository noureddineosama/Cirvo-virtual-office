using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

public sealed record IngestAttendanceEventCommand(
    AttendanceEventId EventId,
    ScheduledSessionId SessionId,
    MemberId MemberId,
    AttendanceEventType Type,
    DateTimeOffset? ClientReportedAt,
    string? ConnectionId,
    DateTimeOffset? ServerTimestampOverride = null)
    : ICommand<AttendanceSessionDto>, IRequirePermission
{
    public string Permission => Permissions.AttendanceView;
}
