using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Audit.Entities;
using Cirvo.Domain.Enums;
using Cirvo.Infrastructure.Persistence.Context;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfAuditTrail(AppDbContext db, ICurrentUser currentUser, ICorrelationContext correlation, TimeProvider timeProvider) : IAuditTrail
{
    public void Record(AuditCategory category, string action, string? targetType = null, string? targetId = null, string? reason = null, string? beforeJson = null, string? afterJson = null) =>
        db.Add(AuditLog.Record(category, action, currentUser.UserId, targetType, targetId, reason, beforeJson, afterJson, correlation.CorrelationId, timeProvider.GetUtcNow()));
}
