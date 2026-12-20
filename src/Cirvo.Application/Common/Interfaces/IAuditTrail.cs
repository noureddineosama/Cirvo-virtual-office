namespace Cirvo.Application.Common.Interfaces;

/// <summary>Writes immutable audit entries inside the current unit of work (committed or rolled back with the business change).</summary>
public interface IAuditTrail
{
    void Record(Cirvo.Domain.Enums.AuditCategory category, string action, string? targetType = null, string? targetId = null, string? reason = null, string? beforeJson = null, string? afterJson = null);
}
