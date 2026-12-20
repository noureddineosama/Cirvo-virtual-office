using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

public sealed record FinalizeSessionAttendanceCommand(ScheduledSessionId SessionId, DateTimeOffset? AsOfUtc = null)
    : ICommand<int>, IRequirePermission
{
    public string Permission => Permissions.AttendanceAdjust;
}
