using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class CreateHolidayCommandHandler(ISchedulingStore store, IAuditTrail audit)
    : ICommandHandler<CreateHolidayCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateHolidayCommand request, CancellationToken cancellationToken)
    {
        var holiday = Holiday.Declare(request.Name, request.Date, request.TeamId);
        store.AddHoliday(holiday);
        audit.Record(AuditCategory.Schedule, "holiday.created", "Holiday", holiday.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return holiday.Id.Value;
    }
}
