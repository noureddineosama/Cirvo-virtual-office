using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Cirvo.Application.Features.Members;

public sealed record ListInvitationsQuery(InvitationStatus? Status = null, int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<InvitationSummaryDto>>, IRequirePermission
{
    public string Permission => Permissions.MembersManage;
}
