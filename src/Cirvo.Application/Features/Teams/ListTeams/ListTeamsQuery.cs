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

public sealed record ListTeamsQuery(int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<TeamSummaryDto>>, IRequirePermission
{
    public string Permission => Permissions.MembersView;
}
