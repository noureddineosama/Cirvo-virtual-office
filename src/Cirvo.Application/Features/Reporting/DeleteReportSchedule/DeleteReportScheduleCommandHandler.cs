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

internal sealed class DeleteReportScheduleCommandHandler(IReportingStore store)
    : ICommandHandler<DeleteReportScheduleCommand>
{
    public async Task<Result> Handle(DeleteReportScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await store.FindReportScheduleByIdAsync(request.ScheduleId, cancellationToken);
        if (schedule is null)
        {
            return Error.NotFound(ErrorCodes.Reporting.ScheduleNotFound, "Report schedule not found.");
        }

        store.RemoveReportSchedule(schedule);
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
