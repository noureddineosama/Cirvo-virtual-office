using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

public sealed record AdjustAttendanceCommand(
    AttendanceSessionId AttendanceSessionId,
    AttendanceStatus NewStatus,
    string Reason)
    : ICommand<Guid>, IRequirePermission
{
    public string Permission => Permissions.AttendanceAdjust;
}
