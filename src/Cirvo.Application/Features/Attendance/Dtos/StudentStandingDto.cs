using System.Text.Json;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;

namespace Cirvo.Application.Features.Attendance;

public sealed record StudentStandingDto(
    Guid Id,
    Guid MemberId,
    Guid? TeamId,
    StandingPeriod Period,
    DateOnly PeriodStart,
    StudentStandingKind Standing,
    decimal AttendancePercent,
    DateTimeOffset ComputedAt);
