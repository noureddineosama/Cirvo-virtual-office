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

    /// <summary>All seeded permissions grouped by system role.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> RoleMatrix = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["PlatformSuperAdmin"] =
        [
            PlatformRegistrationsReview,
            PlatformOrganizationsManage,
            PlatformSettingsManage,
            PlatformSupportAccess,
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
        ],
        ["SeniorMentor"] =
        [
            MembersView,
            WorkspacesView,
            AccessLinksCreate,
            AccessLinksManage,
            GuestsApprove,
        ],
        ["Student"] =
        [
            WorkspacesView,
        ],
        ["Guest"] =
        [
            GuestEnter,
        ],
    };
}
