using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class RecalculateSessionAttendanceCommandHandler(
    IAttendanceStore store,
    ITimeZoneConverter tz,
    TimeProvider clock)
    : ICommandHandler<RecalculateSessionAttendanceCommand, int>
{
    public async Task<Result<int>> Handle(RecalculateSessionAttendanceCommand request, CancellationToken cancellationToken)
    {
        var scheduledSession = await store.FindScheduledSessionByIdAsync(request.SessionId, cancellationToken);
        if (scheduledSession is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Scheduled session not found.");
        }

        var now = request.AsOfUtc ?? clock.GetUtcNow();
        var expectedMembers = await store.GetExpectedMembersForSessionAsync(scheduledSession, cancellationToken);
        var count = 0;

        foreach (var member in expectedMembers)
        {
            await IngestAttendanceEventCommandHandler.RecalculateOneAsync(scheduledSession, member.Id, now, store, tz, cancellationToken);
            count++;
        }

        await store.SaveChangesAsync(cancellationToken);
        return count;
    }
}
