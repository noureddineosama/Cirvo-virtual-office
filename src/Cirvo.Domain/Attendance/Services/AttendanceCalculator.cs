using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Attendance.Services;

/// <summary>
/// Pure, deterministic attendance calculator (no I/O, no external library dependencies).
/// Implements ADR-010 and Phase 6 rules: server-time truth, event idempotency, order independence,
/// heartbeat-confirmed first join, merged connection intervals with reconnect grace, newest-connection-wins,
/// separate break/idle/media reporting, left-early partial detection, and verification-window absence deferral.
/// </summary>
public static class AttendanceCalculator
{
    public static AttendanceCalculationResult Calculate(AttendanceCalculationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.SessionEndUtc <= input.SessionStartUtc)
        {
            throw new ArgumentException("SessionEndUtc must be after SessionStartUtc.", nameof(input));
        }

        var sessionDurationSeconds = (int)Math.Floor((input.SessionEndUtc - input.SessionStartUtc).TotalSeconds);
        var policy = input.Policy;
        var earlyWindowStart = input.SessionStartUtc.AddMinutes(-policy.EarlyJoinWindowMinutes);
        var verificationWindowEnds = input.SessionEndUtc.AddMinutes(policy.VerificationWindowMinutes);
        var effectiveEndCap = input.NowUtc < input.SessionEndUtc ? input.NowUtc : input.SessionEndUtc;

        // Deduplicate by EventId (idempotency) and sort deterministically by (OccurredAt, EventId) (order independence).
        var orderedEvents = input.Events
            .GroupBy(e => e.EventId)
            .Select(g => g.First())
            .OrderBy(e => e.ServerOccurredAt)
            .ThenBy(e => e.EventId)
            .ToList();

        // Fold connected intervals with "one active connection per user per workspace (newest wins)".
        var rawConnected = new List<RawInterval>();
        var rawBreaks = new List<RawInterval>();

        string? activeConnectionId = null;
        DateTimeOffset? openStart = null;
        DateTimeOffset? lastSeen = null;
        bool openConfirmedByHeartbeat = false;
        DateTimeOffset? breakOpenStart = null;

        DateTimeOffset? firstVerifiedJoinAt = null;
        DateTimeOffset? lastLeftAt = null;
        int disconnectCount = 0;
        int idleSeconds = 0;
        int audioSeconds = 0;
        int videoSeconds = 0;

        void CloseOpenConnection(DateTimeOffset closeAt, bool closedByExplicitLeave)
        {
            if (openStart is null)
            {
                return;
            }

            var end = closeAt < openStart.Value ? openStart.Value : closeAt;
            rawConnected.Add(new RawInterval(openStart.Value, end, activeConnectionId, closedByExplicitLeave, openConfirmedByHeartbeat));
            openStart = null;
            lastSeen = null;
            activeConnectionId = null;
            openConfirmedByHeartbeat = false;
        }

        foreach (var ev in orderedEvents)
        {
            switch (ev.Type)
            {
                case AttendanceEventType.Joined:
                case AttendanceEventType.Reconnected:
                    // Newest connection wins: close previous connection at this timestamp if different.
                    if (openStart is not null && !string.Equals(activeConnectionId, ev.ConnectionId, StringComparison.Ordinal))
                    {
                        CloseOpenConnection(ev.ServerOccurredAt, closedByExplicitLeave: false);
                    }

                    if (openStart is null)
                    {
                        openStart = ev.ServerOccurredAt;
                        lastSeen = ev.ServerOccurredAt;
                        activeConnectionId = ev.ConnectionId;
                        openConfirmedByHeartbeat = false;
                    }
                    else
                    {
                        lastSeen = ev.ServerOccurredAt;
                    }

                    break;

                case AttendanceEventType.Heartbeat:
                    if (openStart is not null && activeConnectionId is not null && ev.ConnectionId is not null
                        && !string.Equals(activeConnectionId, ev.ConnectionId, StringComparison.Ordinal))
                    {
                        // Stale connection heartbeat ignored when a newer connection owns the workspace.
                        break;
                    }

                    if (openStart is null)
                    {
                        openStart = ev.ServerOccurredAt;
                        activeConnectionId = ev.ConnectionId;
                    }

                    // If gap from previous heartbeat on same open interval exceeded disconnect grace, split the interval.
                    if (lastSeen is not null && (ev.ServerOccurredAt - lastSeen.Value).TotalSeconds > policy.DisconnectGraceSeconds)
                    {
                        var staleEnd = lastSeen.Value.AddSeconds(policy.DisconnectGraceSeconds);
                        CloseOpenConnection(staleEnd, closedByExplicitLeave: false);
                        disconnectCount++;
                        openStart = ev.ServerOccurredAt;
                        activeConnectionId = ev.ConnectionId;
                    }

                    openConfirmedByHeartbeat = true;
                    lastSeen = ev.ServerOccurredAt;

                    // Heartbeat-confirmed presence in [earlyWindowStart, SessionEndUtc] establishes FirstVerifiedJoinAt.
                    if (ev.ServerOccurredAt >= earlyWindowStart && ev.ServerOccurredAt <= input.SessionEndUtc)
                    {
                        var candidateJoin = openStart.Value >= earlyWindowStart ? openStart.Value : ev.ServerOccurredAt;
                        if (firstVerifiedJoinAt is null || candidateJoin < firstVerifiedJoinAt.Value)
                        {
                            firstVerifiedJoinAt = candidateJoin;
                        }
                    }

                    // Track media & idle participation separately (bounded per heartbeat slice).
                    if (ev.ServerOccurredAt >= input.SessionStartUtc && ev.ServerOccurredAt <= input.SessionEndUtc)
                    {
                        var sliceSeconds = Math.Max(1, policy.HeartbeatSeconds);
                        if (ev.IdleActive)
                        {
                            idleSeconds += sliceSeconds;
                        }

                        if (ev.AudioActive)
                        {
                            audioSeconds += sliceSeconds;
                        }

                        if (ev.VideoActive)
                        {
                            videoSeconds += sliceSeconds;
                        }
                    }

                    break;

                case AttendanceEventType.Disconnected:
                    if (openStart is not null && (ev.ConnectionId is null || activeConnectionId is null || string.Equals(activeConnectionId, ev.ConnectionId, StringComparison.Ordinal)))
                    {
                        disconnectCount++;
                        CloseOpenConnection(ev.ServerOccurredAt, closedByExplicitLeave: false);
                    }

                    break;

                case AttendanceEventType.Left:
                    if (openStart is not null && (ev.ConnectionId is null || activeConnectionId is null || string.Equals(activeConnectionId, ev.ConnectionId, StringComparison.Ordinal)))
                    {
                        CloseOpenConnection(ev.ServerOccurredAt, closedByExplicitLeave: true);
                        lastLeftAt = ev.ServerOccurredAt;
                    }
                    else if (ev.ServerOccurredAt >= earlyWindowStart && ev.ServerOccurredAt <= input.SessionEndUtc)
                    {
                        lastLeftAt = ev.ServerOccurredAt;
                    }

                    break;

                case AttendanceEventType.BreakStarted:
                    breakOpenStart ??= ev.ServerOccurredAt;
                    break;

                case AttendanceEventType.BreakEnded:
                    if (breakOpenStart is not null)
                    {
                        var breakEnd = ev.ServerOccurredAt < breakOpenStart.Value ? breakOpenStart.Value : ev.ServerOccurredAt;
                        rawBreaks.Add(new RawInterval(breakOpenStart.Value, breakEnd, ev.ConnectionId, true, true));
                        breakOpenStart = null;
                    }

                    break;
            }
        }

        // Close any still-open connection up to min(lastSeen + disconnectGrace, effectiveEndCap).
        if (openStart is not null && lastSeen is not null)
        {
            var graceCap = lastSeen.Value.AddSeconds(policy.DisconnectGraceSeconds);
            var closeAt = graceCap < effectiveEndCap ? graceCap : effectiveEndCap;
            if (closeAt < lastSeen.Value)
            {
                closeAt = lastSeen.Value;
            }

            CloseOpenConnection(closeAt, closedByExplicitLeave: false);
        }

        if (breakOpenStart is not null && effectiveEndCap > breakOpenStart.Value)
        {
            rawBreaks.Add(new RawInterval(breakOpenStart.Value, effectiveEndCap, null, false, true));
        }

        // Merge overlapping connected intervals and bridge short disconnects within DisconnectGraceSeconds
        // (unless the previous interval ended with an explicit Left).
        var mergedConnected = MergeIntervals(rawConnected, policy.DisconnectGraceSeconds);
        var mergedBreaks = MergeIntervals(rawBreaks, reconnectGraceSeconds: 0);

        // Clip intervals to [SessionStartUtc, SessionEndUtc] so sum(intervals) <= session window always holds.
        var clippedConnected = ClipIntervals(mergedConnected, input.SessionStartUtc, input.SessionEndUtc);
        var clippedBreaks = ClipIntervals(mergedBreaks, input.SessionStartUtc, input.SessionEndUtc);

        var connectedSeconds = Math.Min(sessionDurationSeconds, SumSeconds(clippedConnected));
        var breakSeconds = Math.Min(sessionDurationSeconds, SumSeconds(clippedBreaks));
        idleSeconds = Math.Min(connectedSeconds, idleSeconds);
        audioSeconds = Math.Min(connectedSeconds, audioSeconds);
        videoSeconds = Math.Min(connectedSeconds, videoSeconds);

        var elapsedSessionSeconds = input.NowUtc <= input.SessionStartUtc
            ? 0
            : Math.Min(sessionDurationSeconds, (int)Math.Floor((input.NowUtc - input.SessionStartUtc).TotalSeconds));
        var disconnectedSeconds = Math.Max(0, elapsedSessionSeconds - connectedSeconds);

        // Determine last activity / left-early seconds.
        if (lastLeftAt is null && clippedConnected.Count > 0)
        {
            lastLeftAt = clippedConnected[^1].EndedAt;
        }

        var leftEarlySeconds = 0;
        if (firstVerifiedJoinAt is not null && lastLeftAt is not null && input.NowUtc >= input.SessionEndUtc && lastLeftAt.Value < input.SessionEndUtc)
        {
            leftEarlySeconds = Math.Max(0, (int)Math.Floor((input.SessionEndUtc - lastLeftAt.Value).TotalSeconds));
        }

        // Lateness formulas: raw = max(0, first_verified_join - start), counted = max(0, raw - grace).
        var rawLatenessSeconds = firstVerifiedJoinAt is null
            ? 0
            : Math.Max(0, (int)Math.Floor((firstVerifiedJoinAt.Value - input.SessionStartUtc).TotalSeconds));
        var countedLatenessSeconds = Math.Max(0, rawLatenessSeconds - (policy.GraceMinutes * 60));

        // Status resolution.
        var isFinalWindowReached = input.NowUtc >= verificationWindowEnds;
        var status = ResolveStatus(
            input.HasApprovedAbsence,
            firstVerifiedJoinAt,
            countedLatenessSeconds,
            connectedSeconds,
            sessionDurationSeconds,
            policy.MinAttendancePercent,
            input.NowUtc,
            input.SessionEndUtc,
            isFinalWindowReached);

        var computedIntervals = new List<ComputedInterval>(clippedConnected.Count + clippedBreaks.Count);
        foreach (var c in clippedConnected)
        {
            computedIntervals.Add(new ComputedInterval(IntervalKind.Connected, c.StartedAt, c.EndedAt, c.ConnectionId));
        }

        foreach (var b in clippedBreaks)
        {
            computedIntervals.Add(new ComputedInterval(IntervalKind.Break, b.StartedAt, b.EndedAt, b.ConnectionId));
        }

        return new AttendanceCalculationResult(
            status,
            firstVerifiedJoinAt,
            lastLeftAt,
            rawLatenessSeconds,
            countedLatenessSeconds,
            connectedSeconds,
            disconnectedSeconds,
            breakSeconds,
            idleSeconds,
            audioSeconds,
            videoSeconds,
            disconnectCount,
            leftEarlySeconds,
            isFinalWindowReached,
            verificationWindowEnds,
            computedIntervals);
    }

    public static StudentStandingKind ComputeStanding(decimal attendancePercent, int minAttendancePercent = 80, bool hasPendingReview = false)
    {
        if (hasPendingReview)
        {
            return StudentStandingKind.UnderReview;
        }

        if (attendancePercent < minAttendancePercent)
        {
            return StudentStandingKind.BelowMinimum;
        }

        if (attendancePercent < minAttendancePercent + 5)
        {
            return StudentStandingKind.Watching;
        }

        return StudentStandingKind.OnTrack;
    }

    private static AttendanceStatus ResolveStatus(
        bool hasApprovedAbsence,
        DateTimeOffset? firstVerifiedJoinAt,
        int countedLatenessSeconds,
        int connectedSeconds,
        int sessionDurationSeconds,
        int minAttendancePercent,
        DateTimeOffset nowUtc,
        DateTimeOffset sessionEndUtc,
        bool isFinalWindowReached)
    {
        if (hasApprovedAbsence)
        {
            return AttendanceStatus.Excused;
        }

        if (firstVerifiedJoinAt is null)
        {
            if (isFinalWindowReached)
            {
                return AttendanceStatus.Absent;
            }

            return nowUtc >= sessionEndUtc ? AttendanceStatus.PendingReview : AttendanceStatus.Scheduled;
        }

        if (nowUtc >= sessionEndUtc && sessionDurationSeconds > 0)
        {
            var connectedPercent = (decimal)connectedSeconds * 100m / sessionDurationSeconds;
            if (connectedPercent < minAttendancePercent)
            {
                return AttendanceStatus.PartialAttendance;
            }
        }

        return countedLatenessSeconds > 0 ? AttendanceStatus.Late : AttendanceStatus.OnTime;
    }

    private static List<RawInterval> MergeIntervals(List<RawInterval> intervals, int reconnectGraceSeconds)
    {
        if (intervals.Count == 0)
        {
            return [];
        }

        var sorted = intervals
            .Where(i => i.EndedAt >= i.StartedAt)
            .OrderBy(i => i.StartedAt)
            .ThenBy(i => i.EndedAt)
            .ToList();

        if (sorted.Count == 0)
        {
            return [];
        }

        var merged = new List<RawInterval> { sorted[0] };
        for (var i = 1; i < sorted.Count; i++)
        {
            var prev = merged[^1];
            var cur = sorted[i];
            var gapSeconds = (cur.StartedAt - prev.EndedAt).TotalSeconds;
            var canBridge = gapSeconds <= 0 || (!prev.ClosedByExplicitLeave && gapSeconds <= reconnectGraceSeconds);

            if (canBridge)
            {
                var newEnd = cur.EndedAt > prev.EndedAt ? cur.EndedAt : prev.EndedAt;
                merged[^1] = prev with
                {
                    EndedAt = newEnd,
                    ClosedByExplicitLeave = cur.EndedAt >= prev.EndedAt ? cur.ClosedByExplicitLeave : prev.ClosedByExplicitLeave,
                    ConfirmedByHeartbeat = prev.ConfirmedByHeartbeat || cur.ConfirmedByHeartbeat,
                };
            }
            else
            {
                merged.Add(cur);
            }
        }

        return merged;
    }

    private static List<RawInterval> ClipIntervals(List<RawInterval> intervals, DateTimeOffset windowStart, DateTimeOffset windowEnd)
    {
        var result = new List<RawInterval>();
        foreach (var interval in intervals)
        {
            var start = interval.StartedAt < windowStart ? windowStart : interval.StartedAt;
            var end = interval.EndedAt > windowEnd ? windowEnd : interval.EndedAt;
            if (end > start)
            {
                result.Add(interval with { StartedAt = start, EndedAt = end });
            }
        }

        return result;
    }

    private static int SumSeconds(List<RawInterval> intervals)
    {
        var total = 0d;
        foreach (var interval in intervals)
        {
            total += (interval.EndedAt - interval.StartedAt).TotalSeconds;
        }

        return (int)Math.Floor(total);
    }

    private sealed record RawInterval(
        DateTimeOffset StartedAt,
        DateTimeOffset EndedAt,
        string? ConnectionId,
        bool ClosedByExplicitLeave,
        bool ConfirmedByHeartbeat);
}

public sealed record AttendancePolicySnapshot(
    int GraceMinutes = 10,
    int HeartbeatSeconds = 30,
    int MinAttendancePercent = 80,
    int VerificationWindowMinutes = 30,
    int DisconnectGraceSeconds = 90,
    int EarlyJoinWindowMinutes = 15);

public sealed record AttendanceSignal(
    Guid EventId,
    AttendanceEventType Type,
    DateTimeOffset ServerOccurredAt,
    string? ConnectionId = null,
    bool AudioActive = false,
    bool VideoActive = false,
    bool IdleActive = false);

public sealed record AttendanceCalculationInput(
    DateTimeOffset SessionStartUtc,
    DateTimeOffset SessionEndUtc,
    AttendancePolicySnapshot Policy,
    IReadOnlyList<AttendanceSignal> Events,
    bool HasApprovedAbsence,
    DateTimeOffset NowUtc);

public sealed record ComputedInterval(
    IntervalKind Kind,
    DateTimeOffset StartedAt,
    DateTimeOffset EndedAt,
    string? ConnectionId);

public sealed record AttendanceCalculationResult(
    AttendanceStatus Status,
    DateTimeOffset? FirstVerifiedJoinAt,
    DateTimeOffset? LastLeftAt,
    int RawLatenessSeconds,
    int CountedLatenessSeconds,
    int ConnectedSeconds,
    int DisconnectedSeconds,
    int BreakSeconds,
    int IdleSeconds,
    int AudioSeconds,
    int VideoSeconds,
    int DisconnectCount,
    int LeftEarlySeconds,
    bool IsFinalWindowReached,
    DateTimeOffset VerificationWindowEndsAtUtc,
    IReadOnlyList<ComputedInterval> Intervals);
