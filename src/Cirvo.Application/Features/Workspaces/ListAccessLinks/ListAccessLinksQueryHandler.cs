using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Workspaces.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Workspaces;

internal sealed class ListAccessLinksQueryHandler(
    IWorkspaceStore store,
    ICurrentUser currentUser,
    TimeProvider clock) : IQueryHandler<ListAccessLinksQuery, CursorPage<AccessLinkDto>>
{
    public async Task<Result<CursorPage<AccessLinkDto>>> Handle(ListAccessLinksQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        MemberId? createdByFilter = null;

        // Mentors only see links they created; Org Admins (who have workspaces.manage) see all org links.
        if (!currentUser.HasPermission(Permissions.WorkspacesManage))
        {
            var self = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
            if (self is null)
            {
                return new CursorPage<AccessLinkDto>([], null);
            }

            createdByFilter = self.Id;
        }

        var now = clock.GetUtcNow();
        var links = await store.ListAccessLinksAsync(createdByFilter, cancellationToken);
        var ordered = links.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id.Value).AsEnumerable();

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(l => l.CreatedAt < ts || (l.CreatedAt == ts && l.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(l => new AccessLinkDto(
            l.Id.Value,
            l.Type.ToString(),
            l.WorkspaceId?.Value,
            l.RoomId?.Value,
            l.GetStatus(now).ToString(),
            l.ExpiresAt,
            l.MaxUses,
            l.UseCount,
            l.HostApprovalRequired,
            l.AllowMicrophone,
            l.AllowCamera,
            l.AllowScreenShare,
            l.AllowChat,
            l.CreatedAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<AccessLinkDto>(items, next);
    }
}
