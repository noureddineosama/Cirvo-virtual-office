using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Wolverine;

namespace Cirvo.Infrastructure.Messaging;

/// <summary>
/// Wolverine middleware (applied to every handler): restores the tenant from the envelope before the consumer runs, so the
/// consumer's database work happens under the right row-level-security context. A message without a valid tenant header is
/// rejected (retried, then dead-lettered) and is never processed "globally" (roadmap section 11.3).
/// </summary>
public static class TenantMessageMiddleware
{
    public static void Before(Envelope envelope, ITenantContextAccessor tenant)
    {
        if (!envelope.Headers.TryGetValue(MessagingHeaders.TenantId, out var raw) || !Guid.TryParse(raw, out var id) || id == Guid.Empty)
        {
            throw new InvalidOperationException($"Message {envelope.Id} has no valid '{MessagingHeaders.TenantId}' header; refusing to process it without a tenant.");
        }

        tenant.Set(new TenantId(id));
    }
}
