using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ScheduleRuleDto(
    Guid Id,
    string Name,
    ScheduleKind Kind,
    ScheduleAudience Audience,
    Guid? TeamId,
    Guid? WorkspaceId,
    Guid? RoomId,
    Guid? CurrentVersionId,
    DateTimeOffset? EndedAt,
    IReadOnlyList<ScheduleRuleVersionDto> Versions);
