namespace Cirvo.Application.Common.Constants;

/// <summary>Stable permission codes matching Section 4 of the roadmap.</summary>
public static class Permissions
{
    // Platform Super Admin
    public const string PlatformRegistrationsReview = "platform.registrations.review";
    public const string PlatformOrganizationsManage = "platform.organizations.manage";
    public const string PlatformSettingsManage = "platform.settings.manage";
    public const string PlatformSupportAccess = "platform.support.access";

    // Organization & Audit
    public const string OrganizationManage = "organization.manage";
    public const string AuditView = "audit.view";

    // Members & Teams
    public const string MembersView = "members.view";
    public const string MembersManage = "members.manage";
    public const string MembersRevokeSessions = "members.revoke_sessions";
    public const string MembersChangePhone = "members.change_phone";
    public const string TeamsManage = "teams.manage";

    // Workspaces, Rooms, Access Links & Guests
    public const string WorkspacesView = "workspaces.view";
    public const string WorkspacesManage = "workspaces.manage";
    public const string AccessLinksCreate = "access_links.create";
    public const string AccessLinksManage = "access_links.manage";
    public const string GuestsApprove = "guests.approve";
    public const string GuestEnter = "guest.enter";

    // Scheduling (Phase 5)
    public const string SchedulesView = "schedules.view";
    public const string SchedulesManage = "schedules.manage";
    public const string SessionNotesWrite = "sessions.notes";

    // Attendance (Phase 6)
    public const string AttendanceView = "attendance.view";
    public const string AttendanceAdjust = "attendance.adjust";
    public const string AttendanceCorrectionsRequest = "attendance.corrections.request";
    public const string AttendanceCorrectionsReview = "attendance.corrections.review";

    // Reporting & Notifications (Phase 7)
    public const string ReportsView = "reports.view";
    public const string ReportsExport = "reports.export";
    public const string ReportsSchedule = "reports.schedule";
    public const string NotificationsUse = "notifications.use";

    // Realtime & Media (Phase 8)
    public const string RealtimeConnect = "realtime.connect";
    public const string MediaModerate = "media.moderate";

    // Recordings & Google Drive (Phase 9)
    public const string RecordingsStart = "recordings.start";
    public const string RecordingsView = "recordings.view";
    public const string RecordingsManage = "recordings.manage";

    // Billing & Entitlements (Phase 10)
    public const string BillingView = "billing.view";
    public const string BillingManage = "billing.manage";

    // Chat & Messaging
    public const string MessagingUse = "messaging.use";
    public const string MessagingManage = "messaging.manage";

    /// <summary>All seeded permissions grouped by system role.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> RoleMatrix = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["PlatformSuperAdmin"] =
        [
            PlatformRegistrationsReview,
            PlatformOrganizationsManage,
            PlatformSettingsManage,
            PlatformSupportAccess,
            NotificationsUse,
        ],
        ["OrganizationAdmin"] =
        [
            OrganizationManage,
            AuditView,
            MembersView,
            MembersManage,
            MembersRevokeSessions,
            MembersChangePhone,
            TeamsManage,
            WorkspacesView,
            WorkspacesManage,
            AccessLinksCreate,
            AccessLinksManage,
            GuestsApprove,
            SchedulesView,
            SchedulesManage,
            SessionNotesWrite,
            AttendanceView,
            AttendanceAdjust,
            AttendanceCorrectionsReview,
            ReportsView,
            ReportsExport,
            ReportsSchedule,
            NotificationsUse,
            RealtimeConnect,
            MediaModerate,
            RecordingsStart,
            RecordingsView,
            RecordingsManage,
            BillingView,
            BillingManage,
            MessagingUse,
            MessagingManage,
        ],
        ["SeniorMentor"] =
        [
            MembersView,
            WorkspacesView,
            AccessLinksCreate,
            AccessLinksManage,
            GuestsApprove,
            SchedulesView,
            SessionNotesWrite,
            AttendanceView,
            AttendanceCorrectionsRequest,
            ReportsView,
            ReportsExport,
            NotificationsUse,
            RealtimeConnect,
            MediaModerate,
            RecordingsStart,
            RecordingsView,
            MessagingUse,
        ],
        ["Student"] =
        [
            WorkspacesView,
            SchedulesView,
            AttendanceView,
            AttendanceCorrectionsRequest,
            ReportsView,
            NotificationsUse,
            RealtimeConnect,
            RecordingsView,
            MessagingUse,
        ],
        ["Guest"] =
        [
            GuestEnter,
            RealtimeConnect,
        ],
    };
}
