using Cirvo.Domain.Enums;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Infrastructure.Time;
using FluentAssertions;
using NodaTime;

namespace Cirvo.Tests;

public sealed class SchedulingTimeZoneBoundaryTests
{
    private readonly NodaTimeZoneConverter _sut = new(DateTimeZoneProviders.Tzdb);

    [Fact]
    public void Spring_forward_dst_gap_resolves_cleanly_in_America_New_York()
    {
        // 2026-03-08 02:00 jumps to 03:00 in America/New_York.
        var (startUtc, endUtc) = _sut.ResolveLocalOccurrence(
            new DateOnly(2026, 3, 8),
            new TimeOnly(2, 30),
            new TimeOnly(4, 0),
            "America/New_York");

        endUtc.Should().BeAfter(startUtc);
        // 04:00 EDT is 08:00 UTC.
        endUtc.Should().Be(new DateTimeOffset(2026, 3, 8, 8, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void Fall_back_dst_ambiguity_resolves_deterministically_in_America_New_York()
    {
        // 2026-11-01 01:30 occurs twice (EDT -04 and EST -05); lenient resolver picks first occurrence (EDT -04 -> 05:30 UTC).
        var (startUtc, endUtc) = _sut.ResolveLocalOccurrence(
            new DateOnly(2026, 11, 1),
            new TimeOnly(1, 30),
            new TimeOnly(3, 0),
            "America/New_York");

        startUtc.Should().Be(new DateTimeOffset(2026, 11, 1, 5, 30, 0, TimeSpan.Zero));
        // 03:00 EST (-05) is 08:00 UTC, so duration is 2h30m across the fall-back hour.
        endUtc.Should().Be(new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero));
        (endUtc - startUtc).Should().Be(TimeSpan.FromMinutes(150));
    }

    [Fact]
    public void Midnight_crossing_session_ends_on_next_local_calendar_day()
    {
        var (startUtc, endUtc) = _sut.ResolveLocalOccurrence(
            new DateOnly(2026, 6, 15),
            new TimeOnly(23, 0),
            new TimeOnly(1, 30),
            "Africa/Cairo");

        (endUtc - startUtc).Should().Be(TimeSpan.FromMinutes(150));
        _sut.ToLocalDate(startUtc, "Africa/Cairo").Should().Be(new DateOnly(2026, 6, 15));
        _sut.ToLocalDate(endUtc, "Africa/Cairo").Should().Be(new DateOnly(2026, 6, 16));
    }

    [Fact]
    public void Time_zone_change_shifts_utc_start_accurately()
    {
        var date = new DateOnly(2026, 1, 15);
        var (cairoStart, _) = _sut.ResolveLocalOccurrence(date, new TimeOnly(18, 0), new TimeOnly(20, 0), "Africa/Cairo");
        var (londonStart, _) = _sut.ResolveLocalOccurrence(date, new TimeOnly(18, 0), new TimeOnly(20, 0), "Europe/London");

        // In January, Cairo is UTC+2 and London is UTC+0.
        (londonStart - cairoStart).Should().Be(TimeSpan.FromHours(2));
    }

    [Fact]
    public void Invalid_time_zone_is_rejected()
    {
        _sut.IsValidTimeZone("Mars/Olympus_Mons").Should().BeFalse();
        _sut.IsValidTimeZone("Africa/Cairo").Should().BeTrue();
    }

    [Fact]
    public void Scheduled_session_lifecycle_enforces_valid_transitions_and_finalized_immutability()
    {
        var start = new DateTimeOffset(2026, 5, 1, 16, 0, 0, TimeSpan.Zero);
        var end = start.AddHours(2);
        var session = ScheduledSession.Materialize(null, null, ScheduleKind.CohortSession, "Sprint Review", start, end, "UTC", 10, "{}", end.AddMinutes(30));

        session.IsMutable(start.AddMinutes(-5)).Should().BeTrue();
        session.IsMutable(start.AddMinutes(5)).Should().BeFalse();

        session.TryTransitionTo(SessionStatus.Live, start).Should().BeTrue();
        session.TryTransitionTo(SessionStatus.Cancelled, start).Should().BeFalse();
        session.TryTransitionTo(SessionStatus.Ended, end).Should().BeTrue();
        session.TryTransitionTo(SessionStatus.Finalized, end.AddMinutes(30)).Should().BeTrue();
        session.FinalizedAt.Should().Be(end.AddMinutes(30));

        // Finalized session is immutable.
        session.TryTransitionTo(SessionStatus.Cancelled, end.AddHours(1)).Should().BeFalse();
        session.TryTransitionTo(SessionStatus.Live, end.AddHours(1)).Should().BeFalse();
    }
}
