using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class ListCorrectionRequestsQueryHandler(IAttendanceStore store, ICurrentUser currentUser)
    : IQueryHandler<ListCorrectionRequestsQuery, IReadOnlyList<CorrectionRequestDto>>
{
    public async Task<Result<IReadOnlyList<CorrectionRequestDto>>> Handle(ListCorrectionRequestsQuery request, CancellationToken cancellationToken)
    {
        MemberId? requesterFilter = null;
        if (!currentUser.HasPermission(Permissions.AttendanceCorrectionsReview) && currentUser.UserId is { } userId)
        {
            var caller = await store.GetMemberByUserIdAsync(userId, cancellationToken);
            if (caller is null)
            {
                return Array.Empty<CorrectionRequestDto>();
            }

            requesterFilter = caller.Id;
        }

        var list = await store.ListCorrectionRequestsAsync(request.State, requesterFilter, cancellationToken);
        return list.Select(AttendanceHelpers.ToDto).ToList();
    }
}
