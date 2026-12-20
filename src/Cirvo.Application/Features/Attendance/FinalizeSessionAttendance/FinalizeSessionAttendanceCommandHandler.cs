using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Attendance;

internal sealed class FinalizeSessionAttendanceCommandHandler(
    IAttendanceStore store,
    ITimeZoneConverter tz,
    TimeProvider clock,
    IAuditTrail audit)
    : ICommandHandler<FinalizeSessionAttendanceCommand, int>
{
    public async Task<Result<int>> Handle(FinalizeSessionAttendanceCommand request, CancellationToken cancellationToken)
    {
        var scheduledSession = await store.FindScheduledSessionByIdAsync(request.SessionId, cancellationToken);
        if (scheduledSession is null)
        {
            return Error.NotFound(ErrorCodes.Attendance.SessionNotFound, "Scheduled session not found.");
        }

        var now = request.AsOfUtc ?? clock.GetUtcNow();
        var effectiveFinalTime = now >= scheduledSession.VerificationWindowEndsAtUtc
            ? now
            : scheduledSession.VerificationWindowEndsAtUtc;

        var expectedMembers = await store.GetExpectedMembersForSessionAsync(scheduledSession, cancellationToken);
        var policy = AttendanceHelpers.ParsePolicySnapshot(scheduledSession);
        var monthStart = new DateOnly(scheduledSession.StartsAtUtc.Year, scheduledSession.StartsAtUtc.Month, 1);
        var monthStartUtc = new DateTimeOffset(monthStart.Year, monthStart.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var monthEndUtc = monthStartUtc.AddMonths(1);

        var finalizedCount = 0;
        foreach (var member in expectedMembers)
        {
            var attendance = await IngestAttendanceEventCommandHandler.RecalculateOneAsync(
                scheduledSession,
                member.Id,
                effectiveFinalTime,
                store,
                tz,
                cancellationToken);
            attendance.MarkFinal(effectiveFinalTime);
            finalizedCount++;
        }

        if (scheduledSession.Status is SessionStatus.Scheduled or SessionStatus.Live)
        {
            scheduledSession.TryTransitionTo(SessionStatus.Ended, effectiveFinalTime);
        }

        scheduledSession.TryTransitionTo(SessionStatus.Finalized, effectiveFinalTime);
        await store.SaveChangesAsync(cancellationToken);

        // Refresh monthly StudentStanding read model for each expected member.
        foreach (var member in expectedMembers)
        {
            var (total, attended, hasPending) = await store.GetMemberAttendanceStatsAsync(member.Id, monthStartUtc, monthEndUtc, cancellationToken);
            var pct = total == 0 ? 100m : Math.Round((decimal)attended * 100m / total, 2);
            var kind = AttendanceCalculator.ComputeStanding(pct, policy.MinAttendancePercent, hasPending);
            var existing = await store.FindStudentStandingAsync(member.Id, StandingPeriod.Month, monthStart, cancellationToken);
            if (existing is null)
            {
                var teamId = await store.GetPrimaryTeamIdForMemberAsync(member.Id, cancellationToken);
                store.AddStudentStanding(StudentStanding.Compute(member.Id, teamId, StandingPeriod.Month, monthStart, kind, pct, effectiveFinalTime));
            }
            else
            {
                existing.Update(kind, pct, effectiveFinalTime);
            }
        }

        audit.Record(AuditCategory.Attendance, "attendance.session.finalized", "ScheduledSession", scheduledSession.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return finalizedCount;
    }
}
