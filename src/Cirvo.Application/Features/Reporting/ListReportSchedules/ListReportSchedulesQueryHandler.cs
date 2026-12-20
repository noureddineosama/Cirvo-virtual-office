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

internal sealed class ListReportSchedulesQueryHandler(IReportingStore store)
    : IQueryHandler<ListReportSchedulesQuery, IReadOnlyList<ReportScheduleDto>>
{
    public async Task<Result<IReadOnlyList<ReportScheduleDto>>> Handle(ListReportSchedulesQuery request, CancellationToken cancellationToken)
    {
        var list = await store.ListReportSchedulesAsync(cancellationToken);
        return list.Select(s => new ReportScheduleDto(s.Id.Value, s.Frequency, s.DayOfWeek, s.SendAtLocalTime, s.RecipientsJson, s.Enabled, s.LastRunAt)).ToList();
    }
}
