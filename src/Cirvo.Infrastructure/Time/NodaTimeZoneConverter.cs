using Cirvo.Application.Common.Interfaces;
using NodaTime;
using NodaTime.TimeZones;

namespace Cirvo.Infrastructure.Time;

/// <summary>NodaTime-backed DST-safe IANA time zone converter.</summary>
public sealed class NodaTimeZoneConverter(IDateTimeZoneProvider tzdb) : ITimeZoneConverter
{
    public bool IsValidTimeZone(string timeZoneId) =>
        !string.IsNullOrWhiteSpace(timeZoneId) && tzdb.GetZoneOrNull(timeZoneId) is not null;

    public (DateTimeOffset StartsAtUtc, DateTimeOffset EndsAtUtc) ResolveLocalOccurrence(
        DateOnly localDate,
        TimeOnly startLocal,
        TimeOnly endLocal,
        string timeZoneId)
    {
        var zone = tzdb.GetZoneOrNull(timeZoneId)
            ?? throw new ArgumentException($"Unknown IANA time zone '{timeZoneId}'.", nameof(timeZoneId));

        var startDateTime = new LocalDateTime(localDate.Year, localDate.Month, localDate.Day, startLocal.Hour, startLocal.Minute, startLocal.Second);
        var endDate = endLocal <= startLocal ? localDate.AddDays(1) : localDate;
        var endDateTime = new LocalDateTime(endDate.Year, endDate.Month, endDate.Day, endLocal.Hour, endLocal.Minute, endLocal.Second);

        // Leniently maps skipped spring-forward times forward to the transition instant and picks the earlier offset on fall-back.
        var zonedStart = zone.ResolveLocal(startDateTime, Resolvers.LenientResolver);
        var zonedEnd = zone.ResolveLocal(endDateTime, Resolvers.LenientResolver);

        var startUtc = zonedStart.ToInstant().ToDateTimeOffset();
        var endUtc = zonedEnd.ToInstant().ToDateTimeOffset();

        if (endUtc <= startUtc)
        {
            // Defensive guard for extreme DST fold where end == start after lenient resolution.
            endUtc = startUtc.AddHours(1);
        }

        return (startUtc, endUtc);
    }

    public DateOnly ToLocalDate(DateTimeOffset utc, string timeZoneId)
    {
        var zone = tzdb.GetZoneOrNull(timeZoneId) ?? DateTimeZone.Utc;
        var local = Instant.FromDateTimeOffset(utc).InZone(zone).Date;
        return new DateOnly(local.Year, local.Month, local.Day);
    }

    public TimeOnly ToLocalTime(DateTimeOffset utc, string timeZoneId)
    {
        var zone = tzdb.GetZoneOrNull(timeZoneId) ?? DateTimeZone.Utc;
        var local = Instant.FromDateTimeOffset(utc).InZone(zone).TimeOfDay;
        return new TimeOnly(local.Hour, local.Minute, local.Second);
    }
}
