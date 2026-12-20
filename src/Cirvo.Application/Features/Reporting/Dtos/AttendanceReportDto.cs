using System.Globalization;
using System.Text;
using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Reporting;

public sealed record AttendanceReportDto(
    int TotalRows,
    int OnTimeCount,
    int LateCount,
    int AbsentCount,
    int ExcusedCount,
    int PartialCount,
    int PendingReviewCount,
    int TotalConnectedMinutes,
    IReadOnlyList<AttendanceReportRow> Rows);
