namespace Cirvo.Application.Common.Constants;

/// <summary>Names of the platform's feature flags (also the keys under <c>FeatureManagement</c> in configuration).</summary>
public static class FeatureNames
{
    public const string Messaging = "messaging";
    public const string TwoFactor = "two_factor";
    public const string BillingGateway = "billing_gateway";
    public const string GoogleCalendar = "google_calendar";

    public static readonly IReadOnlyList<string> All = [Messaging, TwoFactor, BillingGateway, GoogleCalendar];
}
