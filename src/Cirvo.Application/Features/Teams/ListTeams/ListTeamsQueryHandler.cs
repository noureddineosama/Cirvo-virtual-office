using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Teams;

internal sealed class ListTeamsQueryHandler(ITenancyStore tenancyStore)
    : IQueryHandler<ListTeamsQuery, CursorPage<TeamSummaryDto>>
{
    public async Task<Result<CursorPage<TeamSummaryDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var teams = await tenancyStore.ListTeamsAsync(cancellationToken);
        var ordered = teams.Where(t => t.ArchivedAt is null).OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id.Value).AsEnumerable();

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(t => t.CreatedAt < ts || (t.CreatedAt == ts && t.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var items = slice.Select(t => new TeamSummaryDto(
            t.Id.Value,
            t.Name,
            t.Description,
            t.MentorAssignments.FirstOrDefault(m => m.UnassignedAt is null)?.MentorMemberId.Value,
            t.Members.Count(m => m.LeftAt is null),
            t.CreatedAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<TeamSummaryDto>(items, next);
    }
}
