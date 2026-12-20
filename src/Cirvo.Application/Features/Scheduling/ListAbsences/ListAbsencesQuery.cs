using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ListAbsencesQuery(MemberId? MemberId, AbsenceStatus? Status)
    : IQuery<IReadOnlyList<AbsenceDto>>, IRequirePermission
{
    public string Permission => Permissions.SchedulesView;
}
