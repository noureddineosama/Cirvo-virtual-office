using System.Text.Json;
using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using Cirvo.Domain.Scheduling.Entities;
using FluentValidation;

namespace Cirvo.Application.Features.Scheduling;

internal sealed class CheckScheduleConflictsQueryHandler(ISchedulingStore store)
    : IQueryHandler<CheckScheduleConflictsQuery, ConflictCheckResultDto>
{
    public async Task<Result<ConflictCheckResultDto>> Handle(CheckScheduleConflictsQuery request, CancellationToken cancellationToken)
    {
        var overlapping = await store.FindOverlappingSessionsAsync(
            request.StartsAtUtc,
            request.EndsAtUtc,
            request.TeamId,
            request.RoomId,
            request.ExcludeSessionId,
            cancellationToken);

        return new ConflictCheckResultDto(overlapping.Count > 0, overlapping.Select(SchedulingHelpers.ToDto).ToList());
    }
}
