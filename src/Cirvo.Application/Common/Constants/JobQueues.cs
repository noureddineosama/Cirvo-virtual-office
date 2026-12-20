namespace Cirvo.Application.Common.Constants;

/// <summary>Hangfire queues by priority (roadmap Phase 1). Workers listen in this order.</summary>
public static class JobQueues
{
    public const string Critical = "critical";
    public const string Default = "default";
    public const string Reports = "reports";
    public const string Notifications = "notifications";
    public const string Recordings = "recordings";
    public const string Billing = "billing";
    public const string Maintenance = "maintenance";

    public static readonly string[] All = [Critical, Default, Reports, Notifications, Recordings, Billing, Maintenance];
}
