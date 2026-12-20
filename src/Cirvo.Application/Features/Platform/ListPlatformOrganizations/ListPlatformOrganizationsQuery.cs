using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Platform;

public sealed record ListPlatformOrganizationsQuery(OrganizationStatus? Status = null, string? Search = null, int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<PlatformOrganizationDto>>, IPlatformScoped, IRequirePermission
{
    public string Permission => Permissions.PlatformOrganizationsManage;
}
