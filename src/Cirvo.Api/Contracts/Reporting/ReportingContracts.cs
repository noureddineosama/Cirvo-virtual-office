using Cirvo.Domain.Enums;

namespace Cirvo.Api.Contracts.Reporting;

public sealed record CreateExportJobRequest(
    DateTimeOffset? FromUtc = null,
    DateTimeOffset? ToUtc = null,
    Guid? TeamId = null,
    Guid? MemberId = null);

public sealed record CreateReportScheduleRequest(
    ReportFrequency Frequency,
    DayOfWeek? DayOfWeek,
    TimeOnly SendAtLocalTime,
    string RecipientsJson);
