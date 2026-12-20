using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

internal sealed class ListInvitationsQueryHandler(ITenancyStore tenancyStore)
    : IQueryHandler<ListInvitationsQuery, CursorPage<InvitationSummaryDto>>
{
    public async Task<Result<CursorPage<InvitationSummaryDto>>> Handle(ListInvitationsQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var invitations = await tenancyStore.ListInvitationsAsync(request.Status, cancellationToken);
        var ordered = invitations.OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id.Value).AsEnumerable();

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(i => i.CreatedAt < ts || (i.CreatedAt == ts && i.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(i => new InvitationSummaryDto(i.Id.Value, i.PhoneE164, i.TeamId?.Value, i.RoleId.Value, i.Status.ToString(), i.ResendCount, i.ExpiresAt, i.CreatedAt)).ToList();
        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<InvitationSummaryDto>(items, next);
    }
}
