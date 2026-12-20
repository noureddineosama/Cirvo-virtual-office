namespace Cirvo.Application.Features.Audit;

public sealed record AuditLogDto(
    Guid Id,
    string Category,
    string Action,
    Guid? ActorUserId,
    string? TargetType,
    string? TargetId,
    string? Reason,
    DateTimeOffset OccurredAt);
