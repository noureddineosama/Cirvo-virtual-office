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

public sealed record AdminDashboardDto(
    int PresentNow,
    int Expected,
    int OnTime,
    int Late,
    int Absent,
    int Excused,
    int PendingReview,
    decimal AttendanceRatePercent,
    IReadOnlyList<TeamComparisonDto> TeamsCompared);
