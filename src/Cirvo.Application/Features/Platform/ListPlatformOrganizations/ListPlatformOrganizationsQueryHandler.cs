using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class ListPlatformOrganizationsQueryHandler(IPlatformStore platformStore)
    : IQueryHandler<ListPlatformOrganizationsQuery, CursorPage<PlatformOrganizationDto>>
{
    public async Task<Result<CursorPage<PlatformOrganizationDto>>> Handle(ListPlatformOrganizationsQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var orgs = await platformStore.ListOrganizationsAsync(request.Status, request.Search, cancellationToken);

        IEnumerable<Domain.Tenancy.Entities.Organization> ordered = orgs
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id.Value);

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(o => o.CreatedAt < ts || (o.CreatedAt == ts && o.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var dtos = slice.Select(o => new PlatformOrganizationDto(
            o.Id.Value,
            o.Name,
            o.Slug,
            o.Status.ToString(),
            o.TimeZoneId,
            o.Language,
            o.TrialEndsAt,
            o.SuspendedAt,
            o.SuspensionReason,
            o.CreatedAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<PlatformOrganizationDto>(dtos, next);
    }
}
