using System.Text.Json;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Jobs;

/// <summary>
/// Batch consumer that reads heartbeats from Redis Streams and folds them into merged
/// <see cref="ConnectionInterval"/> rows (never one interval row per heartbeat).
/// </summary>
public sealed class HeartbeatBatchConsumerJob(
    IHeartbeatStream stream,
    AppDbContext db,
    ITenantContextAccessor tenantAccessor,
    ITimeZoneConverter tz,
    ILogger<HeartbeatBatchConsumerJob> logger)
{
    public async Task<int> ProcessBatchAsync(int batchSize = 200, CancellationToken cancellationToken = default)
    {
        var records = await stream.ReadBatchAsync(batchSize, cancellationToken);
        if (records.Count == 0)
        {
            return 0;
        }

        var ackIds = new List<string>(records.Count);

        foreach (var byTenant in records.GroupBy(r => r.Message.TenantId))
        {
            tenantAccessor.Set(byTenant.Key);
            try
            {
                var touchedPairs = new HashSet<(Domain.Common.Identifiers.ScheduledSessionId SessionId, Domain.Common.Identifiers.MemberId MemberId)>();

                foreach (var rec in byTenant)
                {
                    var m = rec.Message;
                    if (!await db.Set<AttendanceEvent>().AnyAsync(e => e.Id == m.EventId, cancellationToken))
                    {
                        db.Set<AttendanceEvent>().Add(AttendanceEvent.Record(
                            m.EventId,
                            m.SessionId,
                            m.MemberId,
                            m.Type,
                            m.ServerOccurredAt,
                            m.ClientReportedAt,
                            m.ConnectionId));
                    }

                    touchedPairs.Add((m.SessionId, m.MemberId));
                    ackIds.Add(rec.StreamEntryId);
                }

                await db.SaveChangesAsync(cancellationToken);

                foreach (var (sessionId, memberId) in touchedPairs)
                {
                    var scheduled = await db.Set<ScheduledSession>().FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);
                    if (scheduled is null)
                    {
                        continue;
                    }

                    var events = await db.Set<AttendanceEvent>()
                        .Where(e => e.ScheduledSessionId == sessionId && e.MemberId == memberId)
                        .OrderBy(e => e.OccurredAt)
                        .ToListAsync(cancellationToken);

                    var signals = events.Select(e => new AttendanceSignal(e.Id.Value, e.Type, e.OccurredAt, e.ConnectionId)).ToList();
                    var localDate = tz.ToLocalDate(scheduled.StartsAtUtc, scheduled.TimeZoneId);
                    var hasAbsence = await db.Set<Absence>().AnyAsync(
                        a => a.MemberId == memberId && a.Status == AbsenceStatus.Approved && a.FromDate <= localDate && a.ToDate >= localDate,
                        cancellationToken);

                    AttendancePolicySnapshot policy;
                    try
                    {
                        policy = JsonSerializer.Deserialize<AttendancePolicySnapshot>(scheduled.PolicySnapshotJson)
                            ?? new AttendancePolicySnapshot(GraceMinutes: scheduled.GraceMinutes);
                    }
                    catch (JsonException)
                    {
                        policy = new AttendancePolicySnapshot(GraceMinutes: scheduled.GraceMinutes);
                    }

                    var maxTs = events.Count > 0 ? events[^1].OccurredAt : scheduled.StartsAtUtc;
                    var calc = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
                        scheduled.StartsAtUtc,
                        scheduled.EndsAtUtc,
                        policy,
                        signals,
                        hasAbsence,
                        maxTs));

                    var attendance = await db.Set<AttendanceSession>()
                        .FirstOrDefaultAsync(a => a.ScheduledSessionId == sessionId && a.MemberId == memberId, cancellationToken);
                    if (attendance is null)
                    {
                        attendance = AttendanceSession.Expect(sessionId, memberId, scheduled.VerificationWindowEndsAtUtc);
                        db.Set<AttendanceSession>().Add(attendance);
                    }

                    attendance.ApplyCalculation(
                        calc.Status,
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

                    var existing = await db.Set<ConnectionInterval>()
                        .Where(i => i.AttendanceSessionId == attendance.Id)
                        .ToListAsync(cancellationToken);
                    if (existing.Count > 0)
                    {
                        db.Set<ConnectionInterval>().RemoveRange(existing);
                    }

                    foreach (var ci in calc.Intervals)
                    {
                        db.Set<ConnectionInterval>().Add(ConnectionInterval.Open(attendance.Id, ci.Kind, ci.StartedAt, ci.ConnectionId, ci.EndedAt));
                    }
                }

                await db.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                tenantAccessor.Clear();
            }
        }

        await stream.AcknowledgeAsync(ackIds, cancellationToken);
        logger.LogInformation("Processed {Count} heartbeat stream messages", ackIds.Count);
        return ackIds.Count;
    }
}
