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

public sealed record GetAttendanceReportQuery(
    DateTimeOffset? FromUtc,
    DateTimeOffset? ToUtc,
    TeamId? TeamId,
    MemberId? MemberId,
    bool IncludeOptional = false)
    : IQuery<AttendanceReportDto>, IRequirePermission
{
    public string Permission => Permissions.ReportsView;
}
