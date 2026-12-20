using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class ListAbsencesQueryHandler(ISchedulingStore store, ICurrentUser currentUser)
    : IQueryHandler<ListAbsencesQuery, IReadOnlyList<AbsenceDto>>
{
    public async Task<Result<IReadOnlyList<AbsenceDto>>> Handle(ListAbsencesQuery request, CancellationToken cancellationToken)
    {
        var filterMemberId = request.MemberId;
        if (!currentUser.HasPermission(Permissions.SchedulesManage) && currentUser.UserId is { } userId)
        {
            var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (caller is null)
            {
                return Array.Empty<AbsenceDto>();
            }

            filterMemberId = caller.Id;
        }

        var list = await store.ListAbsencesAsync(filterMemberId, request.Status, cancellationToken);
        return list.Select(a => new AbsenceDto(a.Id.Value, a.MemberId.Value, a.FromDate, a.ToDate, a.Reason, a.Status, a.DecidedByMemberId?.Value)).ToList();
    }
}
