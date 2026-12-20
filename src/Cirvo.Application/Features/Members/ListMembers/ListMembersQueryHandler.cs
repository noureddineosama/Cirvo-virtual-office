using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Members;

internal sealed class ListMembersQueryHandler(
    ITenancyStore tenancyStore,
    ICurrentUser currentUser) : IQueryHandler<ListMembersQuery, CursorPage<MemberSummaryDto>>
{
    public async Task<Result<CursorPage<MemberSummaryDto>>> Handle(ListMembersQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        IReadOnlySet<MemberId>? cohortFilter = null;

        // Cohort scoping: users without members.manage (e.g., Mentors) only see members in their assigned teams.
        if (!currentUser.HasPermission(Permissions.MembersManage))
        {
            var self = await tenancyStore.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
            if (self is null)
            {
                return new CursorPage<MemberSummaryDto>([], null);
            }

            cohortFilter = await tenancyStore.GetMentorCohortMemberIdsAsync(self.Id, cancellationToken);
        }

        var rows = await tenancyStore.ListMembersAsync(cohortFilter, cancellationToken);
        var ordered = rows.OrderByDescending(r => r.Member.CreatedAt).ThenByDescending(r => r.Member.Id.Value).AsEnumerable();
        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(r => r.Member.CreatedAt < ts || (r.Member.CreatedAt == ts && r.Member.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(r => new MemberSummaryDto(
            r.Member.Id.Value,
            r.User.Id.Value,
            r.User.FullName,
            r.User.PhoneE164,
            r.Role.Code,
            r.Member.Status.ToString(),
            r.Member.JoinedAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].Member.CreatedAt, slice[^1].Member.Id.Value) : null;
        return new CursorPage<MemberSummaryDto>(items, next);
    }
}
