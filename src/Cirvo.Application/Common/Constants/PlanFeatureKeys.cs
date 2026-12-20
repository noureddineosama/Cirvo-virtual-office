namespace Cirvo.Application.Common.Constants;

/// <summary>Canonical plan feature keys matching ADR-011 and the Billing module.</summary>
public static class PlanFeatureKeys
{
    public const string MaxSeats = "max_seats";
    public const string MaxSpaces = "max_spaces";
    public const string RecordingStorageGb = "recording_storage_gb";
    public const string GuestMinutesPerMonth = "guest_minutes_per_month";
    public const string RecordingsEnabled = "recordings_enabled";
    public const string CsvExportEnabled = "csv_export_enabled";
    public const string ScheduledReportsEnabled = "scheduled_reports_enabled";
    public const string CustomMapsEnabled = "custom_maps_enabled";
}
