using Cirvo.Application.Common.Helpers;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Features.Auth;

public sealed record ListSessionsQuery(int Limit = CursorCodec.DefaultLimit, string? Cursor = null)
    : IQuery<CursorPage<SessionSummaryDto>>, IPlatformScoped;
