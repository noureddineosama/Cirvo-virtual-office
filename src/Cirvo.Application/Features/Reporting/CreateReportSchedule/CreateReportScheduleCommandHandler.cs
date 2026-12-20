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

internal sealed class CreateReportScheduleCommandHandler(IReportingStore store)
    : ICommandHandler<CreateReportScheduleCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateReportScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = ReportSchedule.Create(request.Frequency, request.SendAtLocalTime, request.RecipientsJson, request.DayOfWeek);
        store.AddReportSchedule(schedule);
        await store.SaveChangesAsync(cancellationToken);
        return schedule.Id.Value;
    }
}
