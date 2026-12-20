using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Audit.Entities;

/// <summary>Immutable audit trail. The application role gets INSERT and SELECT only; rows are never updated or deleted by tenants.</summary>
public sealed class AuditLog : TenantRecord<AuditLogId>
{
    private AuditLog()
    {
    }

    public AuditCategory Category { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public UserId? ActorUserId { get; private set; }

    public string? TargetType { get; private set; }

    public string? TargetId { get; private set; }

    public string? Reason { get; private set; }

    public string? BeforeJson { get; private set; }

    public string? AfterJson { get; private set; }

    public string? IpAddress { get; private set; }

    public string? CorrelationId { get; private set; }

    /// <summary>True when a platform staff member touched tenant data (reason required).</summary>
    public bool IsPlatformAccess { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public static AuditLog Record(AuditCategory category, string action, UserId? actor, string? targetType, string? targetId, string? reason, string? beforeJson, string? afterJson, string? correlationId, DateTimeOffset now) => new()
    {
        Id = AuditLogId.New(),
        Category = category,
        Action = Guard.AgainstNullOrWhiteSpace(action),
        ActorUserId = actor,
        TargetType = targetType,
        TargetId = targetId,
        Reason = reason,
        BeforeJson = beforeJson,
        AfterJson = afterJson,
        CorrelationId = correlationId,
        OccurredAt = now,
    };
}
