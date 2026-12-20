using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record ListRegistrationsQuery(RegistrationStatus? Status = null, int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<RegistrationSummaryDto>>, IPlatformScoped, IRequirePermission
{
    public string Permission => Permissions.PlatformRegistrationsReview;
}
