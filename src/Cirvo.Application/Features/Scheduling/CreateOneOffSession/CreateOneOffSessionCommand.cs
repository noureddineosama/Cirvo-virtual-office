using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed record CreateOneOffSessionCommand(
    string Title,
    ScheduleKind Kind,
    TeamId? TeamId,
    WorkspaceId? WorkspaceId,
    RoomId? RoomId,
    DateOnly LocalDate,
    TimeOnly StartLocalTime,
    TimeOnly EndLocalTime,
    string? TimeZoneId,
    int? GraceMinutes,
    bool CountsTowardAttendance)
    : ICommand<Guid>, IRequirePermission
{
    public string Permission => Permissions.SchedulesManage;
}
