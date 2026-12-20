using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

internal sealed class ListRegistrationsQueryHandler(IPlatformStore platformStore)
    : IQueryHandler<ListRegistrationsQuery, CursorPage<RegistrationSummaryDto>>
{
    public async Task<Result<CursorPage<RegistrationSummaryDto>>> Handle(ListRegistrationsQuery request, CancellationToken cancellationToken)
    {
        var limit = CursorCodec.NormalizeLimit(request.Limit);
        var items = await platformStore.ListRegistrationsAsync(request.Status, cancellationToken);

        IEnumerable<Domain.Platform.Entities.CompanyRegistrationRequest> ordered = items
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id.Value);

        if (CursorCodec.TryDecode(request.Cursor, out var ts, out var id))
        {
            ordered = ordered.Where(r => r.CreatedAt < ts || (r.CreatedAt == ts && r.Id.Value.CompareTo(id) < 0));
        }

        var page = ordered.Take(limit + 1).ToList();
        var hasMore = page.Count > limit;
        var slice = page.Take(limit).ToList();
        var dtos = slice.Select(r => new RegistrationSummaryDto(
            r.Id.Value,
            r.CompanyName,
            r.ApplicantName,
            r.PhoneE164,
            r.StudentCountBand,
            r.Status.ToString(),
            r.RejectionReason,
            r.OrganizationId?.Value,
            r.CreatedAt,
            r.ReviewedAt)).ToList();

        var next = hasMore ? CursorCodec.Encode(slice[^1].CreatedAt, slice[^1].Id.Value) : null;
        return new CursorPage<RegistrationSummaryDto>(dtos, next);
    }
}
