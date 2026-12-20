using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;

namespace Cirvo.Domain.Reporting.Entities;

/// <summary>Email report schedule (e.g. daily 08:00 organization time).</summary>
public sealed class ReportSchedule : TenantEntity<ReportScheduleId>
{
    private ReportSchedule()
    {
    }

    public ReportFrequency Frequency { get; private set; }

    public DayOfWeek? DayOfWeek { get; private set; }

    public TimeOnly SendAtLocalTime { get; private set; }

    /// <summary>JSON array of recipient member ids or email addresses.</summary>
    public string RecipientsJson { get; private set; } = "[]";

    public bool Enabled { get; private set; } = true;

    public DateTimeOffset? LastRunAt { get; private set; }

    public static ReportSchedule Create(ReportFrequency frequency, TimeOnly sendAt, string recipientsJson, DayOfWeek? dayOfWeek = null) => new()
    {
        Id = ReportScheduleId.New(),
        Frequency = frequency,
        DayOfWeek = dayOfWeek,
        SendAtLocalTime = sendAt,
        RecipientsJson = recipientsJson,
    };

    public void Update(ReportFrequency frequency, DayOfWeek? dayOfWeek, TimeOnly sendAt, string recipientsJson, bool enabled)
    {
        Frequency = frequency;
        DayOfWeek = dayOfWeek;
        SendAtLocalTime = sendAt;
        RecipientsJson = recipientsJson;
        Enabled = enabled;
    }

    public void MarkRun(DateTimeOffset now) => LastRunAt = now;
}
