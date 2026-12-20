using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ListHolidaysQuery(DateOnly? FromDate, DateOnly? ToDate)
    : IQuery<IReadOnlyList<HolidayDto>>, IRequirePermission
{
    public string Permission => Permissions.SchedulesView;
}
