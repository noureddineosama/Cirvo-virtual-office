using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Application.Features.Scheduling;

public sealed record ConflictCheckResultDto(
    bool HasConflicts,
    IReadOnlyList<ScheduledSessionDto> ConflictingSessions);
