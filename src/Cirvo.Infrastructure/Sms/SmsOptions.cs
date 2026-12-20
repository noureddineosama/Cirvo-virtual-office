namespace Cirvo.Infrastructure.Sms;

/// <summary>SMS anti-pumping controls (country allow-list, global per-minute and daily caps, circuit breaker).</summary>
public sealed class SmsOptions
{
    public const string SectionName = "Sms";

    /// <summary>Allowed ISO-3166 alpha-2 destination regions (default: Egypt launch market).</summary>
    public string[] AllowedRegions { get; set; } = ["EG"];

    public int GlobalPerMinuteCap { get; set; } = 60;

    public int GlobalDailyCap { get; set; } = 1000;

    public int CircuitBreakerFailureThreshold { get; set; } = 5;

    public int CircuitBreakerOpenSeconds { get; set; } = 60;
}
