using Cirvo.Domain.Attendance.Entities;
using Cirvo.Domain.Audit.Entities;
using Cirvo.Domain.Billing.Entities;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Domain.Recordings.Entities;
using Cirvo.Domain.Reporting.Entities;
using Cirvo.Domain.Scheduling.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Persistence.Configurations;

/// <summary>
/// Relationships, unique constraints and indexes for every entity, grouped by module (single source of truth for the schema
/// shape together with the entity classes). Tenant keys/filters/tables are applied centrally in <see cref="AppDbContext"/>.
/// </summary>
internal static class ModelRelationships
{
    public static void Configure(ModelBuilder mb)
    {
        Identity(mb);
        Platform(mb);
        Tenancy(mb);
        Workspaces(mb);
        Scheduling(mb);
        Attendance(mb);
        Recordings(mb);
        Billing(mb);
        Cross(mb);
    }

    private static void Identity(ModelBuilder mb)
    {
        mb.Entity<User>(b =>
        {
            b.HasIndex(x => x.PhoneE164).IsUnique();
        });
        mb.Entity<UserSession>(b =>
        {
            b.GlobalFk(nameof(UserSession.UserId), x => x.User, u => u.Sessions);
            b.GlobalFk(typeof(Organization), nameof(UserSession.OrganizationId), optional: true);
            b.GlobalFk(typeof(Device), nameof(UserSession.DeviceId), optional: true);
            b.HasIndex(x => new { x.UserId, x.RevokedAt });
        });
        mb.Entity<RefreshToken>(b =>
        {
            b.GlobalFk(nameof(RefreshToken.SessionId), x => x.Session, s => s.RefreshTokens);
            b.HasIndex(x => x.TokenHash).IsUnique();
            b.HasIndex(x => x.FamilyId);
        });
        mb.Entity<Device>(b =>
        {
            b.GlobalFk(typeof(User), nameof(Device.UserId), optional: true);
            b.HasIndex(x => x.FingerprintHash);
        });
        mb.Entity<OtpChallenge>(b =>
        {
            b.GlobalFk(typeof(User), nameof(OtpChallenge.UserId), optional: true);
            b.GlobalFk(typeof(Device), nameof(OtpChallenge.DeviceId), optional: true);
            b.HasIndex(x => new { x.PhoneE164, x.CreatedAt });
        });
        mb.Entity<LoginAttempt>(b =>
        {
            b.GlobalFk(typeof(Device), nameof(LoginAttempt.DeviceId), optional: true);
            b.HasIndex(x => new { x.PhoneE164, x.OccurredAt });
            b.HasIndex(x => new { x.IpAddress, x.OccurredAt });
        });
        mb.Entity<TotpCredential>(b =>
        {
            b.GlobalFk(typeof(User), nameof(TotpCredential.UserId));
            b.HasIndex(x => x.UserId).IsUnique();
        });
    }

    private static void Platform(ModelBuilder mb)
    {
        mb.Entity<Role>(b => b.HasIndex(x => x.Code).IsUnique());
        mb.Entity<Permission>(b => b.HasIndex(x => x.Code).IsUnique());
        mb.Entity<RolePermission>(b =>
        {
            b.HasKey(x => new { x.RoleId, x.PermissionId });
            b.GlobalFk(nameof(RolePermission.RoleId), x => x.Role, r => r.RolePermissions);
            b.GlobalFk(nameof(RolePermission.PermissionId), x => x.Permission);
        });
        mb.Entity<CompanyRegistrationRequest>(b =>
        {
            b.GlobalFk(typeof(User), nameof(CompanyRegistrationRequest.ApplicantUserId), optional: true);
            b.GlobalFk(typeof(Organization), nameof(CompanyRegistrationRequest.OrganizationId), optional: true);
            b.HasIndex(x => new { x.PhoneE164, x.Status });
            b.HasIndex(x => x.Status);
        });
        mb.Entity<HelpArticle>(b => b.HasIndex(x => new { x.Slug, x.Language }).IsUnique());
        mb.Entity<PlatformSetting>(b => b.HasIndex(x => x.Key).IsUnique());
        mb.Entity<SupportAccessGrant>(b =>
        {
            b.GlobalFk(typeof(User), nameof(SupportAccessGrant.StaffUserId));
            b.GlobalFk(typeof(Organization), nameof(SupportAccessGrant.OrganizationId));
        });
        mb.Entity<SalesLead>(b => b.GlobalFk(typeof(Organization), nameof(SalesLead.OrganizationId), optional: true));
        mb.Entity<ContactLead>(b => b.HasIndex(x => x.Status));
        mb.Entity<WebhookEvent>(b =>
        {
            b.GlobalFk(typeof(Organization), nameof(WebhookEvent.OrganizationId), optional: true);
            b.HasIndex(x => new { x.Provider, x.ExternalEventId }).IsUnique();
            b.HasIndex(x => new { x.Status, x.ReceivedAt });
        });
    }

    private static void Tenancy(ModelBuilder mb)
    {
        mb.Entity<Organization>(b => b.HasIndex(x => x.Slug).IsUnique());
        mb.Entity<OrganizationMember>(b =>
        {
            b.GlobalFk(typeof(User), nameof(OrganizationMember.UserId));
            b.GlobalFk(typeof(Role), nameof(OrganizationMember.RoleId));
            b.TenantFk(typeof(OrganizationMember), nameof(OrganizationMember.InvitedByMemberId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique();
            // ADR-007: a user has at most one live membership in the whole platform.
            b.HasIndex(x => x.UserId).IsUnique().HasFilter("status <> 'Removed'");
        });
        mb.Entity<Team>(b => b.HasIndex(x => new { x.TenantId, x.Name }).IsUnique());
        mb.Entity<TeamMember>(b =>
        {
            b.TenantFk(nameof(TeamMember.TeamId), x => x.Team, t => t.Members);
            b.TenantFk(typeof(OrganizationMember), nameof(TeamMember.MemberId));
            b.HasIndex(x => new { x.TenantId, x.TeamId, x.MemberId }).IsUnique();
        });
        mb.Entity<MentorAssignment>(b =>
        {
            b.TenantFk(nameof(MentorAssignment.TeamId), x => x.Team, t => t.MentorAssignments);
            b.TenantFk(typeof(OrganizationMember), nameof(MentorAssignment.MentorMemberId));
            b.HasIndex(x => new { x.TenantId, x.TeamId, x.MentorMemberId });
        });
        mb.Entity<InvitationBatch>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(InvitationBatch.CreatedByMemberId));
            b.TenantFk(typeof(Team), nameof(InvitationBatch.TeamId), optional: true);
            b.GlobalFk(typeof(Role), nameof(InvitationBatch.RoleId));
        });
        mb.Entity<Invitation>(b =>
        {
            b.TenantFk(nameof(Invitation.BatchId), x => x.Batch, bt => bt.Invitations, optional: true);
            b.TenantFk(typeof(Team), nameof(Invitation.TeamId), optional: true);
            b.TenantFk(typeof(OrganizationMember), nameof(Invitation.InvitedByMemberId));
            b.GlobalFk(typeof(Role), nameof(Invitation.RoleId));
            b.GlobalFk(typeof(User), nameof(Invitation.AcceptedByUserId), optional: true);
            b.HasIndex(x => x.TokenHash).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.PhoneE164 }).IsUnique().HasFilter("status = 'Pending'");
        });
        mb.Entity<OrganizationPolicy>(b =>
        {
            b.GlobalFk(typeof(Role), nameof(OrganizationPolicy.DefaultGuestRoleId), optional: true);
            b.HasIndex(x => x.TenantId).IsUnique();
        });
        mb.Entity<AttendancePolicy>(b => b.HasIndex(x => new { x.TenantId, x.Version }).IsUnique());
        mb.Entity<TenantFeatureFlag>(b => b.HasIndex(x => new { x.TenantId, x.Key }).IsUnique());
    }

    private static void Workspaces(ModelBuilder mb)
    {
        mb.Entity<Workspace>(b =>
        {
            b.TenantFk(typeof(MapVersion), nameof(Workspace.CurrentMapVersionId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.Slug }).IsUnique();
        });
        mb.Entity<MapVersion>(b =>
        {
            b.TenantFk(nameof(MapVersion.WorkspaceId), x => x.Workspace, w => w.MapVersions);
            b.TenantFk(typeof(OrganizationMember), nameof(MapVersion.PublishedByMemberId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.WorkspaceId, x.VersionNumber }).IsUnique();
        });
        mb.Entity<Room>(b =>
        {
            b.TenantFk(nameof(Room.WorkspaceId), x => x.Workspace, w => w.Rooms);
            b.HasIndex(x => new { x.TenantId, x.WorkspaceId, x.Name }).IsUnique();
        });
        mb.Entity<RoomAccessRule>(b =>
        {
            b.HasOne(x => x.Room).WithOne(r => r.AccessRule)
                .HasForeignKey<RoomAccessRule>("TenantId", nameof(RoomAccessRule.RoomId))
                .HasPrincipalKey<Room>("TenantId", "Id")
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.TenantId, x.RoomId }).IsUnique();
        });
        mb.Entity<AccessLink>(b =>
        {
            b.TenantFk(typeof(Workspace), nameof(AccessLink.WorkspaceId), optional: true);
            b.TenantFk(typeof(Room), nameof(AccessLink.RoomId), optional: true);
            b.TenantFk(typeof(OrganizationMember), nameof(AccessLink.CreatedByMemberId));
            b.TenantFk(typeof(OrganizationMember), nameof(AccessLink.RevokedByMemberId), optional: true);
            b.GlobalFk(typeof(User), nameof(AccessLink.BoundUserId), optional: true);
            b.HasIndex(x => x.TokenHash).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.ExpiresAt });
        });
        mb.Entity<AccessLinkUsage>(b =>
        {
            b.TenantFk(nameof(AccessLinkUsage.LinkId), x => x.Link, l => l.Usages);
            b.TenantFk(typeof(GuestIdentity), nameof(AccessLinkUsage.GuestIdentityId), optional: true);
            b.GlobalFk(typeof(User), nameof(AccessLinkUsage.UserId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.LinkId, x.UsedAt });
        });
        mb.Entity<GuestIdentity>(b => b.TenantFk(nameof(GuestIdentity.AccessLinkId), x => x.AccessLink, l => l.Guests));
        mb.Entity<GuestJoinRequest>(b =>
        {
            b.TenantFk(nameof(GuestJoinRequest.LinkId), x => x.Link, l => l.JoinRequests);
            b.TenantFk(typeof(GuestIdentity), nameof(GuestJoinRequest.GuestIdentityId));
            b.TenantFk(typeof(Room), nameof(GuestJoinRequest.RoomId), optional: true);
            b.TenantFk(typeof(OrganizationMember), nameof(GuestJoinRequest.DecidedByMemberId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.Status });
        });
        mb.Entity<GuestMinuteUsage>(b => b.HasIndex(x => new { x.TenantId, x.PeriodMonth }).IsUnique());
    }

    private static void Scheduling(ModelBuilder mb)
    {
        mb.Entity<ScheduleRule>(b =>
        {
            b.TenantFk(typeof(Team), nameof(ScheduleRule.TeamId), optional: true);
            b.TenantFk(typeof(Workspace), nameof(ScheduleRule.WorkspaceId), optional: true);
            b.TenantFk(typeof(Room), nameof(ScheduleRule.RoomId), optional: true);
            b.TenantFk(typeof(ScheduleRuleVersion), nameof(ScheduleRule.CurrentVersionId), optional: true);
        });
        mb.Entity<ScheduleRuleVersion>(b =>
        {
            b.TenantFk(nameof(ScheduleRuleVersion.RuleId), x => x.Rule, r => r.Versions);
            b.HasIndex(x => new { x.TenantId, x.RuleId, x.VersionNumber }).IsUnique();
        });
        mb.Entity<ScheduleRuleMember>(b =>
        {
            b.TenantFk(nameof(ScheduleRuleMember.RuleId), x => x.Rule, r => r.Members);
            b.TenantFk(typeof(OrganizationMember), nameof(ScheduleRuleMember.MemberId));
            b.HasIndex(x => new { x.TenantId, x.RuleId, x.MemberId }).IsUnique();
        });
        mb.Entity<ScheduledSession>(b =>
        {
            b.TenantFk(typeof(ScheduleRule), nameof(ScheduledSession.RuleId), optional: true);
            b.TenantFk(typeof(ScheduleRuleVersion), nameof(ScheduledSession.RuleVersionId), optional: true);
            b.TenantFk(typeof(Team), nameof(ScheduledSession.TeamId), optional: true);
            b.TenantFk(typeof(Workspace), nameof(ScheduledSession.WorkspaceId), optional: true);
            b.TenantFk(typeof(Room), nameof(ScheduledSession.RoomId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.StartsAtUtc });
            b.HasIndex(x => new { x.TenantId, x.Status, x.VerificationWindowEndsAtUtc });
        });
        mb.Entity<Holiday>(b =>
        {
            b.TenantFk(typeof(Team), nameof(Holiday.TeamId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.Date });
        });
        mb.Entity<Absence>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(Absence.MemberId));
            b.TenantFk(typeof(OrganizationMember), nameof(Absence.DecidedByMemberId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.MemberId, x.FromDate });
        });
        mb.Entity<SessionNote>(b =>
        {
            b.TenantFk(nameof(SessionNote.SessionId), x => x.Session, s => s.Notes);
            b.TenantFk(typeof(OrganizationMember), nameof(SessionNote.AuthorMemberId));
        });
    }

    private static void Attendance(ModelBuilder mb)
    {
        mb.Entity<AttendanceSession>(b =>
        {
            b.TenantFk(typeof(ScheduledSession), nameof(AttendanceSession.ScheduledSessionId));
            b.TenantFk(typeof(OrganizationMember), nameof(AttendanceSession.MemberId));
            b.HasIndex(x => new { x.TenantId, x.ScheduledSessionId, x.MemberId }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.MemberId, x.Status });
            b.HasIndex(x => new { x.TenantId, x.IsFinal, x.FinalizesAt });
        });
        mb.Entity<AttendanceEvent>(b =>
        {
            b.TenantFk(typeof(ScheduledSession), nameof(AttendanceEvent.ScheduledSessionId));
            b.TenantFk(typeof(OrganizationMember), nameof(AttendanceEvent.MemberId));
            b.HasIndex(x => new { x.TenantId, x.ScheduledSessionId, x.MemberId, x.OccurredAt });
        });
        mb.Entity<ConnectionInterval>(b =>
        {
            b.TenantFk(nameof(ConnectionInterval.AttendanceSessionId), x => x.AttendanceSession, s => s.Intervals);
            b.HasIndex(x => new { x.TenantId, x.AttendanceSessionId, x.StartedAt });
        });
        mb.Entity<AttendanceAdjustment>(b =>
        {
            b.TenantFk(nameof(AttendanceAdjustment.AttendanceSessionId), x => x.AttendanceSession, s => s.Adjustments);
            b.TenantFk(typeof(OrganizationMember), nameof(AttendanceAdjustment.AdjustedByMemberId));
            b.TenantFk(typeof(CorrectionRequest), nameof(AttendanceAdjustment.CorrectionRequestId), optional: true);
        });
        mb.Entity<CorrectionRequest>(b =>
        {
            b.TenantFk(nameof(CorrectionRequest.AttendanceSessionId), x => x.AttendanceSession, s => s.CorrectionRequests);
            b.TenantFk(typeof(OrganizationMember), nameof(CorrectionRequest.RequesterMemberId));
            b.TenantFk(typeof(OrganizationMember), nameof(CorrectionRequest.ReviewedByMemberId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.State });
        });
        mb.Entity<StudentStanding>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(StudentStanding.MemberId));
            b.TenantFk(typeof(Team), nameof(StudentStanding.TeamId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.MemberId, x.Period, x.PeriodStart }).IsUnique();
        });
    }

    private static void Recordings(ModelBuilder mb)
    {
        mb.Entity<DriveConnection>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(DriveConnection.ConnectedByMemberId), optional: true);
            b.HasIndex(x => x.TenantId).IsUnique();
        });
        mb.Entity<Recording>(b =>
        {
            b.TenantFk(typeof(ScheduledSession), nameof(Recording.ScheduledSessionId), optional: true);
            b.TenantFk(typeof(Room), nameof(Recording.RoomId), optional: true);
            b.TenantFk(typeof(Team), nameof(Recording.TeamId), optional: true);
            b.TenantFk(typeof(OrganizationMember), nameof(Recording.StartedByMemberId));
            b.HasIndex(x => new { x.TenantId, x.Status });
            b.HasIndex(x => new { x.TenantId, x.ScheduledSessionId });
            b.HasIndex(x => x.DriveFileId);
        });
        mb.Entity<RecordingConsent>(b =>
        {
            b.TenantFk(nameof(RecordingConsent.RecordingId), x => x.Recording, r => r.Consents);
            b.TenantFk(typeof(OrganizationMember), nameof(RecordingConsent.MemberId), optional: true);
            b.TenantFk(typeof(GuestIdentity), nameof(RecordingConsent.GuestIdentityId), optional: true);
        });
        mb.Entity<UploadAttempt>(b =>
        {
            b.TenantFk(nameof(UploadAttempt.RecordingId), x => x.Recording, r => r.UploadAttempts);
            b.HasIndex(x => new { x.TenantId, x.RecordingId, x.AttemptNumber }).IsUnique();
        });
        mb.Entity<RecordingAccessLog>(b =>
        {
            b.TenantFk(nameof(RecordingAccessLog.RecordingId), x => x.Recording, r => r.AccessLogs);
            b.TenantFk(typeof(OrganizationMember), nameof(RecordingAccessLog.MemberId));
            b.HasIndex(x => new { x.TenantId, x.RecordingId, x.AccessedAt });
        });
    }

    private static void Billing(ModelBuilder mb)
    {
        mb.Entity<Plan>(b => b.HasIndex(x => x.Code).IsUnique());
        mb.Entity<PlanFeature>(b =>
        {
            b.GlobalFk(nameof(PlanFeature.PlanId), x => x.Plan, p => p.Features);
            b.HasIndex(x => new { x.PlanId, x.FeatureKey }).IsUnique();
        });
        mb.Entity<Subscription>(b =>
        {
            b.GlobalFk(typeof(Plan), nameof(Subscription.PlanId));
            b.HasIndex(x => x.TenantId).IsUnique();
            b.HasIndex(x => x.ProviderSubscriptionId);
        });
        mb.Entity<Invoice>(b =>
        {
            b.TenantFk(nameof(Invoice.SubscriptionId), x => x.Subscription, sub => sub.Invoices);
            b.HasIndex(x => new { x.TenantId, x.Number }).IsUnique();
        });
        mb.Entity<UsageMeter>(b => b.HasIndex(x => new { x.TenantId, x.Key, x.PeriodStart }).IsUnique());
        mb.Entity<PaymentMethod>(b => b.HasIndex(x => new { x.TenantId, x.IsDefault }));
    }

    private static void Cross(ModelBuilder mb)
    {
        mb.Entity<AuditLog>(b =>
        {
            b.GlobalFk(typeof(User), nameof(AuditLog.ActorUserId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.OccurredAt });
            b.HasIndex(x => new { x.TenantId, x.TargetType, x.TargetId });
        });
        mb.Entity<Notification>(b =>
        {
            b.GlobalFk(typeof(User), nameof(Notification.RecipientUserId));
            b.HasIndex(x => new { x.TenantId, x.RecipientUserId, x.ReadAt });
        });
        mb.Entity<NotificationPreference>(b =>
        {
            b.GlobalFk(typeof(User), nameof(NotificationPreference.UserId));
            b.HasIndex(x => new { x.TenantId, x.UserId, x.Type }).IsUnique();
        });
        mb.Entity<NotificationDelivery>(b =>
        {
            b.TenantFk(nameof(NotificationDelivery.NotificationId), x => x.Notification, n => n.Deliveries, optional: true);
            b.HasIndex(x => new { x.TenantId, x.Status });
        });
        mb.Entity<DailyAttendanceSummary>(b =>
        {
            b.TenantFk(typeof(Team), nameof(DailyAttendanceSummary.TeamId), optional: true);
            b.HasIndex(x => new { x.TenantId, x.Date, x.TeamId });
        });
        mb.Entity<MemberPeriodSummary>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(MemberPeriodSummary.MemberId));
            b.HasIndex(x => new { x.TenantId, x.MemberId, x.Period, x.PeriodStart }).IsUnique();
        });
        mb.Entity<ExportJob>(b =>
        {
            b.TenantFk(typeof(OrganizationMember), nameof(ExportJob.RequestedByMemberId));
            b.HasIndex(x => new { x.TenantId, x.Status });
        });
        mb.Entity<ReportSchedule>(b => b.HasIndex(x => new { x.TenantId, x.Enabled }));
        mb.Entity<Channel>(b => b.TenantFk(typeof(Team), nameof(Channel.TeamId), optional: true));
        mb.Entity<ChannelMember>(b =>
        {
            b.TenantFk(nameof(ChannelMember.ChannelId), x => x.Channel, c => c.Members);
            b.TenantFk(typeof(OrganizationMember), nameof(ChannelMember.MemberId));
            b.HasIndex(x => new { x.TenantId, x.ChannelId, x.MemberId }).IsUnique();
        });
        mb.Entity<Message>(b =>
        {
            b.TenantFk(typeof(Channel), nameof(Message.ChannelId));
            b.TenantFk(typeof(OrganizationMember), nameof(Message.SenderMemberId));
            b.HasIndex(x => new { x.TenantId, x.ChannelId, x.SentAt });
        });
    }
}
