using Cirvo.Domain.Attendance.Services;
using Cirvo.Domain.Enums;
using FluentAssertions;

namespace Cirvo.Tests;

public sealed class AttendanceCalculatorTests
{
    private static readonly DateTimeOffset SessionStart = new(2026, 6, 1, 18, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset SessionEnd = SessionStart.AddHours(2); // 18:00 - 20:00
    private static readonly AttendancePolicySnapshot DefaultPolicy = new(
        GraceMinutes: 10,
        HeartbeatSeconds: 30,
        MinAttendancePercent: 80,
        VerificationWindowMinutes: 30,
        DisconnectGraceSeconds: 90,
        EarlyJoinWindowMinutes: 15);

    [Fact]
    public void Join_at_607_with_10min_grace_is_OnTime_with_zero_counted_lateness()
    {
        var joinTime = SessionStart.AddMinutes(7);
        var events = BuildSteadyHeartbeats("c1", joinTime, SessionEnd);

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            events,
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(35)));

        result.Status.Should().Be(AttendanceStatus.OnTime);
        result.FirstVerifiedJoinAt.Should().Be(joinTime);
        result.RawLatenessSeconds.Should().Be(420);
        result.CountedLatenessSeconds.Should().Be(0);
    }

    [Fact]
    public void Join_at_615_with_10min_grace_is_Late_with_5min_counted_lateness()
    {
        var joinTime = SessionStart.AddMinutes(15);
        var events = BuildSteadyHeartbeats("c1", joinTime, SessionEnd);

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            events,
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(35)));

        result.Status.Should().Be(AttendanceStatus.Late);
        result.FirstVerifiedJoinAt.Should().Be(joinTime);
        result.RawLatenessSeconds.Should().Be(900);
        result.CountedLatenessSeconds.Should().Be(300);
    }

    [Fact]
    public void Schedule_alone_without_events_is_not_Absent_until_verification_window_ends()
    {
        var duringVerification = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            [],
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(15)));

        duringVerification.Status.Should().Be(AttendanceStatus.PendingReview);
        duringVerification.IsFinalWindowReached.Should().BeFalse();

        var afterVerification = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            [],
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(30)));

        afterVerification.Status.Should().Be(AttendanceStatus.Absent);
        afterVerification.IsFinalWindowReached.Should().BeTrue();
    }

    [Fact]
    public void Approved_absence_produces_Excused_even_without_events()
    {
        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            [],
            HasApprovedAbsence: true,
            NowUtc: SessionEnd.AddHours(1)));

        result.Status.Should().Be(AttendanceStatus.Excused);
    }

    [Fact]
    public void Reconnect_within_90s_grace_bridges_gap_and_never_double_counts()
    {
        var events = new List<AttendanceSignal>();
        events.AddRange(BuildSteadyHeartbeats("c1", SessionStart, SessionStart.AddMinutes(30), includeLeft: false));
        events.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Disconnected, SessionStart.AddMinutes(30), "c1"));
        // Reconnect 60s later (within 90s reconnect grace)
        events.AddRange(BuildSteadyHeartbeats("c2", SessionStart.AddMinutes(31), SessionEnd));

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            events,
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(35)));

        result.DisconnectCount.Should().Be(1);
        result.ConnectedSeconds.Should().Be(7200);
        result.Intervals.Count(i => i.Kind == IntervalKind.Connected).Should().Be(1);
    }

    [Fact]
    public void Left_early_below_80_percent_produces_PartialAttendance()
    {
        // Connected for only 60 of 120 minutes (50% < 80%)
        var events = BuildSteadyHeartbeats("c1", SessionStart, SessionStart.AddMinutes(60));

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            events,
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(35)));

        result.Status.Should().Be(AttendanceStatus.PartialAttendance);
        result.LeftEarlySeconds.Should().Be(3600);
        result.ConnectedSeconds.Should().Be(3600);
    }

    [Fact]
    public void Breaks_idle_and_media_are_reported_separately()
    {
        var events = new List<AttendanceSignal>
        {
            new(Guid.CreateVersion7(), AttendanceEventType.Joined, SessionStart, "c1"),
            new(Guid.CreateVersion7(), AttendanceEventType.Heartbeat, SessionStart.AddSeconds(30), "c1", AudioActive: true, VideoActive: true, IdleActive: false),
            new(Guid.CreateVersion7(), AttendanceEventType.BreakStarted, SessionStart.AddMinutes(10), "c1"),
            new(Guid.CreateVersion7(), AttendanceEventType.Heartbeat, SessionStart.AddMinutes(15), "c1", AudioActive: false, VideoActive: false, IdleActive: true),
            new(Guid.CreateVersion7(), AttendanceEventType.BreakEnded, SessionStart.AddMinutes(20), "c1"),
            new(Guid.CreateVersion7(), AttendanceEventType.Left, SessionEnd, "c1"),
        };

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart,
            SessionEnd,
            DefaultPolicy,
            events,
            HasApprovedAbsence: false,
            NowUtc: SessionEnd.AddMinutes(35)));

        result.BreakSeconds.Should().Be(600);
        result.AudioSeconds.Should().Be(30);
        result.VideoSeconds.Should().Be(30);
        result.IdleSeconds.Should().Be(30);
    }

    [Fact]
    public void Property_invariants_hold_for_random_event_streams_order_independence_idempotency_and_window_bounds()
    {
        var rng = new Random(20261220);
        var sessionWindowSeconds = (int)(SessionEnd - SessionStart).TotalSeconds;

        for (var trial = 0; trial < 50; trial++)
        {
            var events = new List<AttendanceSignal>();
            var count = rng.Next(5, 60);
            var connIndex = 0;

            for (var i = 0; i < count; i++)
            {
                var offsetSeconds = rng.Next(-1200, sessionWindowSeconds + 1200);
                var ts = SessionStart.AddSeconds(offsetSeconds);
                var types = new[]
                {
                    AttendanceEventType.Joined,
                    AttendanceEventType.Heartbeat,
                    AttendanceEventType.Disconnected,
                    AttendanceEventType.Reconnected,
                    AttendanceEventType.Left,
                };
                var type = types[rng.Next(types.Length)];
                if (type is AttendanceEventType.Joined or AttendanceEventType.Reconnected)
                {
                    connIndex++;
                }

                events.Add(new AttendanceSignal(Guid.CreateVersion7(), type, ts, $"conn-{connIndex}"));
            }

            var baseline = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
                SessionStart, SessionEnd, DefaultPolicy, events, HasApprovedAbsence: false, NowUtc: SessionEnd.AddHours(1)));

            // Invariant 1: sum of connected intervals <= session window
            baseline.ConnectedSeconds.Should().BeInRange(0, sessionWindowSeconds);
            var intervalSum = baseline.Intervals.Where(i => i.Kind == IntervalKind.Connected)
                .Sum(i => (int)Math.Floor((i.EndedAt - i.StartedAt).TotalSeconds));
            intervalSum.Should().BeLessThanOrEqualTo(sessionWindowSeconds);

            // Invariant 2: order independence (shuffled input produces identical output)
            var shuffled = events.OrderBy(_ => rng.Next()).ToList();
            var shuffledResult = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
                SessionStart, SessionEnd, DefaultPolicy, shuffled, HasApprovedAbsence: false, NowUtc: SessionEnd.AddHours(1)));
            shuffledResult.Should().BeEquivalentTo(baseline);

            // Invariant 3: idempotency (duplicated events produce identical output)
            var duplicated = events.Concat(events).ToList();
            var duplicatedResult = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
                SessionStart, SessionEnd, DefaultPolicy, duplicated, HasApprovedAbsence: false, NowUtc: SessionEnd.AddHours(1)));
            duplicatedResult.Should().BeEquivalentTo(baseline);
        }
    }

    [Fact]
    public void Reconnect_storm_remains_bounded_and_deterministic()
    {
        var events = new List<AttendanceSignal>();
        for (var i = 0; i < 100; i++)
        {
            var t = SessionStart.AddSeconds(i * 60);
            var conn = $"storm-{i}";
            events.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Joined, t, conn));
            events.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Heartbeat, t.AddSeconds(15), conn));
            events.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Disconnected, t.AddSeconds(30), conn));
        }

        var result = AttendanceCalculator.Calculate(new AttendanceCalculationInput(
            SessionStart, SessionEnd, DefaultPolicy, events, HasApprovedAbsence: false, NowUtc: SessionEnd.AddHours(1)));

        result.ConnectedSeconds.Should().BeLessThanOrEqualTo(7200);
        result.DisconnectCount.Should().Be(100);
    }

    [Theory]
    [InlineData(95, 80, false, StudentStandingKind.OnTrack)]
    [InlineData(82, 80, false, StudentStandingKind.Watching)]
    [InlineData(75, 80, false, StudentStandingKind.BelowMinimum)]
    [InlineData(95, 80, true, StudentStandingKind.UnderReview)]
    public void Student_standing_thresholds_match_policy(decimal pct, int minPct, bool pending, StudentStandingKind expected) =>
        AttendanceCalculator.ComputeStanding(pct, minPct, pending).Should().Be(expected);

    private static List<AttendanceSignal> BuildSteadyHeartbeats(string connId, DateTimeOffset start, DateTimeOffset end, bool includeLeft = true)
    {
        var list = new List<AttendanceSignal>
        {
            new(Guid.CreateVersion7(), AttendanceEventType.Joined, start, connId),
        };

        for (var t = start.AddSeconds(30); t < end; t = t.AddSeconds(30))
        {
            list.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Heartbeat, t, connId));
        }

        if (includeLeft)
        {
            list.Add(new AttendanceSignal(Guid.CreateVersion7(), AttendanceEventType.Left, end, connId));
        }

        return list;
    }
}
