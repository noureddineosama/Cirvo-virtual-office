using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class ListHolidaysQueryHandler(ISchedulingStore store)
    : IQueryHandler<ListHolidaysQuery, IReadOnlyList<HolidayDto>>
{
    public async Task<Result<IReadOnlyList<HolidayDto>>> Handle(ListHolidaysQuery request, CancellationToken cancellationToken)
    {
        var holidays = await store.ListHolidaysAsync(request.FromDate, request.ToDate, cancellationToken);
        return holidays.Select(h => new HolidayDto(h.Id.Value, h.Name, h.Date, h.TeamId?.Value)).ToList();
    }
}
