using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record AbsenceDto(
    Guid Id,
    Guid MemberId,
    DateOnly FromDate,
    DateOnly ToDate,
    string? Reason,
    AbsenceStatus Status,
    Guid? DecidedByMemberId);
