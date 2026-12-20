using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Auth;

internal sealed class ListSessionsQueryHandler(
    IAuthStore authStore,
    ICurrentUser currentUser,
    TimeProvider clock) : IQueryHandler<ListSessionsQuery, CursorPage<SessionSummaryDto>>
{
    public async Task<Result<CursorPage<SessionSummaryDto>>> Handle(ListSessionsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId!.Value;
        var now = clock.GetUtcNow();
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var sessions = await authStore.GetActiveSessionsForUserAsync(userId, now, cancellationToken);
        var currentSessionId = currentUser.SessionId;

        IEnumerable<Domain.Identity.Entities.UserSession> ordered = sessions
            .OrderByDescending(s => s.LastSeenAt)
            .ThenByDescending(s => s.Id.Value);

        if (CursorCodec.TryDecode(request.Cursor, out var cursorTime, out var cursorId))
        {
            ordered = ordered.Where(s =>
                s.LastSeenAt < cursorTime
                || (s.LastSeenAt == cursorTime && s.Id.Value.CompareTo(cursorId) < 0));
        }

        var pagePlusOne = ordered.Take(limit + 1).ToList();
        var hasMore = pagePlusOne.Count > limit;
        var items = pagePlusOne
            .Take(limit)
            .Select(s => new SessionSummaryDto(
                s.Id.Value,
                s.UserAgent,
                s.IpAddress,
                s.CreatedAt,
                s.LastSeenAt,
                s.ExpiresAt,
                currentSessionId is { } cur && cur == s.Id))
            .ToList();

        var nextCursor = hasMore
            ? CursorCodec.Encode(items[^1].LastSeenAt, items[^1].Id)
            : null;

        return new CursorPage<SessionSummaryDto>(items, nextCursor);
    }
}
