using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class DeleteHolidayCommandHandler(ISchedulingStore store, IAuditTrail audit)
    : ICommandHandler<DeleteHolidayCommand>
{
    public async Task<Result> Handle(DeleteHolidayCommand request, CancellationToken cancellationToken)
    {
        var holiday = await store.FindHolidayByIdAsync(request.HolidayId, cancellationToken);
        if (holiday is null)
        {
            return Error.NotFound(ErrorCodes.Scheduling.HolidayNotFound, "Holiday not found.");
        }

        store.RemoveHoliday(holiday);
        audit.Record(AuditCategory.Schedule, "holiday.deleted", "Holiday", holiday.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
