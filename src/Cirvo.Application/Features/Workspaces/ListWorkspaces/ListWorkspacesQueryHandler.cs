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

internal sealed class ListWorkspacesQueryHandler(IWorkspaceStore store)
    : IQueryHandler<ListWorkspacesQuery, CursorPage<WorkspaceDto>>
{
    public async Task<Result<CursorPage<WorkspaceDto>>> Handle(ListWorkspacesQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var workspaces = await store.ListWorkspacesAsync(cancellationToken);
        var ordered = workspaces.Where(w => w.ArchivedAt is null).OrderByDescending(w => w.CreatedAt).ThenByDescending(w => w.Id.Value).AsEnumerable();

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(w => w.CreatedAt < ts || (w.CreatedAt == ts && w.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(w => new WorkspaceDto(w.Id.Value, w.Name, w.Slug, w.IsDefault, w.CurrentMapVersionId?.Value, w.CreatedAt)).ToList();
        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<WorkspaceDto>(items, next);
    }
}
