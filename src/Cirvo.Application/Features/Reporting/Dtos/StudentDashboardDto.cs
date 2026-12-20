using System.Globalization;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Reporting;

public sealed record StudentDashboardDto(
    decimal AttendancePercent,
    int MinimumRequiredPercent,
    bool MeetsMinimum,
    StudentStandingKind Standing,
    int TotalLatenessMinutes,
    decimal AverageLatenessMinutes,
    decimal ConnectedHours,
    int SessionsScheduled,
    int SessionsAttended,
    int OptionalSessionsAttended);
