using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Audit;

internal sealed class ListAuditLogsQueryHandler(ITenancyStore tenancyStore)
    : IQueryHandler<ListAuditLogsQuery, CursorPage<AuditLogDto>>
{
    public async Task<Result<CursorPage<AuditLogDto>>> Handle(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var logs = await tenancyStore.ListAuditLogsAsync(request.Category, request.Action, cancellationToken);
        var ordered = logs.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.Id.Value).AsEnumerable();

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(l => l.OccurredAt < ts || (l.OccurredAt == ts && l.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(l => new AuditLogDto(
            l.Id.Value,
            l.Category.ToString(),
            l.Action,
            l.ActorUserId?.Value,
            l.TargetType,
            l.TargetId,
            l.Reason,
            l.OccurredAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].OccurredAt, slice[^1].Id.Value) : null;
        return new CursorPage<AuditLogDto>(items, next);
    }
}
