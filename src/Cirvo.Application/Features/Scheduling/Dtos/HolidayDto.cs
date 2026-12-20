using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record HolidayDto(
    Guid Id,
    string Name,
    DateOnly Date,
    Guid? TeamId);
