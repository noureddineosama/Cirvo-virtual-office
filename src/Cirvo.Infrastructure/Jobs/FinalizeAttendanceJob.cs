using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Finalization job that runs within 2 minutes of verification window end.
/// Evaluates all expected members, marks <see cref="AttendanceSession.IsFinal"/>,
/// transitions <see cref="ScheduledSession"/> to <see cref="SessionStatus.Finalized"/>,
/// and updates <see cref="StudentStanding"/>.
/// </summary>
public sealed class FinalizeAttendanceJob(
    AppDbContext db,
    ITimeZoneConverter tz,
    TimeProvider clock,
    ILogger<FinalizeAttendanceJob> logger)
{
    public async Task<int> ExecuteForCurrentTenantAsync(CancellationToken cancellationToken = default)
    {
        var now = clock.GetUtcNow();
        var dueSessions = await db.Set<ScheduledSession>()
            .Where(s => s.Status != SessionStatus.Finalized && s.Status != SessionStatus.Cancelled && s.VerificationWindowEndsAtUtc <= now)
            .OrderBy(s => s.StartsAtUtc)
            .ToListAsync(cancellationToken);

        var finalizedSessions = 0;

        foreach (var scheduled in dueSessions)
        {
            var policy = ParsePolicy(scheduled);
            var localDate = tz.ToLocalDate(scheduled.StartsAtUtc, scheduled.TimeZoneId);
            var expectedMembers = await ResolveExpectedMembersAsync(scheduled, cancellationToken);

            foreach (var member in expectedMembers)
            {
                var events = await db.Set<AttendanceEvent>()
                    .Where(e => e.ScheduledSessionId == scheduled.Id && e.MemberId == member.Id)
                    .OrderBy(e => e.OccurredAt)
                    .ToListAsync(cancellationToken);

                var signals = events.Select(e => new AttendanceSignal(e.Id.Value, e.Type, e.OccurredAt, e.ConnectionId)).ToList();
                var hasAbsence = await db.Set<Absence>().AnyAsync(
                    a => a.MemberId == member.Id && a.Status == AbsenceStatus.Approved && a.FromDate <= localDate && a.ToDate >= localDate,
                    cancellationToken);

                var calc = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
                    scheduled.StartsAtUtc,
                    scheduled.EndsAtUtc,
                    policy,
                    signals,
                    hasAbsence,
                    now));

                var attendance = await db.Set<AttendanceSession>()
                    .Include(a => a.Adjustments)
                    .FirstOrDefaultAsync(a => a.ScheduledSessionId == scheduled.Id && a.MemberId == member.Id, cancellationToken);

                if (attendance is null)
                {
                    attendance = AttendanceSession.Expect(scheduled.Id, member.Id, scheduled.VerificationWindowEndsAtUtc);
                    db.Set<AttendanceSession>().Add(attendance);
                }

                var latestAdjustment = attendance.Adjustments.OrderByDescending(a => a.CreatedAt).FirstOrDefault();
                var status = latestAdjustment is not null ? latestAdjustment.NewStatus : calc.Status;

                attendance.ApplyCalculation(
                    status,
                    calc.FirstVerifiedJoinAt,
                    calc.LastLeftAt,
                    calc.RawLatenessSeconds,
                    calc.CountedLatenessSeconds,
                    calc.ConnectedSeconds,
                    calc.DisconnectedSeconds,
                    calc.BreakSeconds,
                    calc.IdleSeconds,
                    calc.AudioSeconds,
                    calc.VideoSeconds,
                    calc.DisconnectCount,
                    calc.LeftEarlySeconds);
                attendance.MarkFinal(now);

                var existingIntervals = await db.Set<ConnectionInterval>()
                    .Where(i => i.AttendanceSessionId == attendance.Id)
                    .ToListAsync(cancellationToken);
                if (existingIntervals.Count > 0)
                {
                    db.Set<ConnectionInterval>().RemoveRange(existingIntervals);
                }

                foreach (var ci in calc.Intervals)
                {
                    db.Set<ConnectionInterval>().Add(ConnectionInterval.Open(attendance.Id, ci.Kind, ci.StartedAt, ci.ConnectionId, ci.EndedAt));
                }
            }

            if (scheduled.Status is SessionStatus.Scheduled or SessionStatus.Live)
            {
                scheduled.TryTransitionTo(SessionStatus.Ended, now);
            }

            scheduled.TryTransitionTo(SessionStatus.Finalized, now);
            finalizedSessions++;
        }

        if (finalizedSessions > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Finalized {Count} scheduled sessions", finalizedSessions);
        }

        return finalizedSessions;
    }

    private async Task<List<OrganizationMember>> ResolveExpectedMembersAsync(ScheduledSession session, CancellationToken cancellationToken)
    {
        if (session.TeamId is { } tid)
        {
            var memberIds = await db.Set<TeamMember>().Where(tm => tm.TeamId == tid).Select(tm => tm.MemberId).ToListAsync(cancellationToken);
            return await db.Set<OrganizationMember>().Where(m => memberIds.Contains(m.Id) && m.Status == MembershipStatus.Active).ToListAsync(cancellationToken);
        }

        return await db.Set<OrganizationMember>().Where(m => m.Status == MembershipStatus.Active).ToListAsync(cancellationToken);
    }

    private static AttendancePolicySnapshot ParsePolicy(ScheduledSession session)
    {
        try
        {
            return JsonSerializer.Deserialize<AttendancePolicySnapshot>(session.PolicySnapshotJson)
                ?? new AttendancePolicySnapshot(GraceMinutes: session.GraceMinutes);
        }
        catch (JsonException)
        {
            return new AttendancePolicySnapshot(GraceMinutes: session.GraceMinutes);
        }
    }
}
