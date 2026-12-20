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

public sealed record TeamComparisonDto(
    Guid TeamId,
    string TeamName,
    int Expected,
    int Present,
    int OnTime,
    int Late,
    int Absent,
    int Excused,
    int PendingReview,
    decimal AttendancePercent,
    int ConnectedMinutes);
