using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Serilog.Context;

namespace Cirvo.Api.Middleware;

/// <summary>
/// Sets correlation id, Idempotency-Key and the tenant (from the authenticated <c>org_id</c> claim only —
/// never from the body or an unvalidated header, SRS §11). Must run after authentication.
/// </summary>
internal sealed class RequestContextMiddleware(RequestDelegate next)
{
    public const string CorrelationHeader = "X-Correlation-Id";

    public async Task InvokeAsync(
        HttpContext context, ICorrelationContext correlation, IIdempotencyKeyAccessor idempotency, ITenantContextAccessor tenant)
    {
        if (context.Request.Headers.TryGetValue(CorrelationHeader, out var id) && !string.IsNullOrWhiteSpace(id))
        {
            correlation.CorrelationId = id.ToString()[..Math.Min(64, id.ToString().Length)];
        }

        context.Response.Headers[CorrelationHeader] = correlation.CorrelationId;
        idempotency.Key = context.Request.Headers["Idempotency-Key"].FirstOrDefault();

        if (context.User.Identity?.IsAuthenticated == true
            && Guid.TryParse(context.User.FindFirst(AuthClaimTypes.OrganizationId)?.Value, out var orgId) && orgId != Guid.Empty)
        {
            tenant.Set(new TenantId(orgId));
        }

        using (LogContext.PushProperty("CorrelationId", correlation.CorrelationId))
        using (LogContext.PushProperty("TenantId", tenant.TenantId?.ToString()))
        {
            await next(context);
        }
    }
}
