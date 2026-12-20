using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Features.Audit;

public sealed record ListAuditLogsQuery(
    AuditCategory? Category = null,
    string? Action = null,
    int Limit = CursorCodec.DefaultLimit,
    string? Cursor = null) : IQuery<CursorPage<AuditLogDto>>, IRequirePermission
{
    public string Permission => Permissions.AuditView;
}
