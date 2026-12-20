namespace Cirvo.Application.Common.Interfaces;

/// <summary>DST-safe IANA time-zone conversion abstraction backed by NodaTime in Infrastructure.</summary>
public interface ITimeZoneConverter
{
    bool IsValidTimeZone(string timeZoneId);

    /// <summary>
    /// Converts a local date and start/end wall-clock time in <paramref name="timeZoneId"/> into UTC instants.
    /// Handles DST spring-forward gaps, fall-back ambiguities, and midnight-crossing sessions (<c>endLocal &lt;= startLocal</c>).
    /// </summary>
    (DateTimeOffset StartsAtUtc, DateTimeOffset EndsAtUtc) ResolveLocalOccurrence(
        DateOnly localDate,
        TimeOnly startLocal,
        TimeOnly endLocal,
        string timeZoneId);

    DateOnly ToLocalDate(DateTimeOffset utc, string timeZoneId);

    TimeOnly ToLocalTime(DateTimeOffset utc, string timeZoneId);
}
