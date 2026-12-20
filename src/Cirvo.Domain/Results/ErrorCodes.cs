namespace Cirvo.Domain.Results;

/// <summary>
/// The error catalogue's stable codes. A code is part of the public API contract: it never changes meaning and is never reused.
/// Format <c>area.snake_case</c>. Every code here must have English and Arabic text in <c>ErrorCatalogue</c> (enforced by a test).
/// Codes for upcoming phases are reserved now so clients and copy can be prepared (the design promises specific messages).
/// </summary>
public static class ErrorCodes
{
    public static class Server
    {
        public const string Error = "server.error";
        public const string Unavailable = "server.unavailable";
    }

    public static class Validation
    {
        public const string Failed = "validation.failed";
    }

    public static class Auth
    {
        public const string Unauthenticated = "auth.unauthenticated";
        public const string Forbidden = "auth.forbidden";

        /// <summary>The single generic sign-in failure: never reveals whether the phone or the password was wrong.</summary>
        public const string InvalidCredentials = "auth.invalid_credentials";
        public const string TooManyAttempts = "auth.too_many_attempts";
        public const string SessionExpired = "auth.session_expired";
        public const string OtpInvalid = "auth.otp_invalid";
        public const string OtpExpired = "auth.otp_expired";
        public const string OtpLocked = "auth.otp_locked";
        public const string ResetTokenInvalid = "auth.reset_token_invalid";
        public const string PasswordTooWeak = "auth.password_too_weak";
        public const string PhoneInUse = "auth.phone_in_use";
        public const string SessionNotFound = "auth.session_not_found";
        public const string MemberNotFound = "auth.member_not_found";
        public const string ReasonRequired = "auth.reason_required";
    }

    public static class Tenant
    {
        public const string NotResolved = "tenant.not_resolved";
    }

    public static class Organization
    {
        /// <summary>Returned only after phone and password were verified, so it never leaks whether a company exists.</summary>
        public const string PendingApproval = "org.pending_approval";
        public const string Rejected = "org.rejected";
        public const string Suspended = "org.suspended";
        public const string ReadOnly = "org.read_only";
        public const string NotFound = "org.not_found";
        public const string TeamNotFound = "org.team_not_found";
        public const string CannotCreateContent = "org.cannot_create_content";
    }

    public static class Platform
    {
        public const string RegistrationNotFound = "platform.registration_not_found";
        public const string RegistrationAlreadyReviewed = "platform.registration_already_reviewed";
        public const string SelfApprovalForbidden = "platform.self_approval_forbidden";
        public const string SettingNotFound = "platform.setting_not_found";
    }

    public static class Workspace
    {
        public const string NotFound = "workspace.not_found";
        public const string RoomNotFound = "workspace.room_not_found";
        public const string MapVersionNotFound = "workspace.map_version_not_found";
        public const string MapSchemaInvalid = "workspace.map_schema_invalid";
        public const string GuestJoinRequestNotFound = "workspace.guest_join_request_not_found";
    }

    public static class Link
    {
        /// <summary>One neutral message for unknown, expired, revoked and used links.</summary>
        public const string Invalid = "link.invalid";
        public const string CapReached = "link.cap_reached";
        public const string ApprovalRequired = "link.approval_required";
    }

    public static class Invitation
    {
        public const string Invalid = "invitation.invalid";
        public const string DuplicatePhone = "invitation.duplicate_phone";
    }

    public static class Scheduling
    {
        public const string RuleNotFound = "scheduling.rule_not_found";
        public const string SessionNotFound = "scheduling.session_not_found";
        public const string HolidayNotFound = "scheduling.holiday_not_found";
        public const string AbsenceNotFound = "scheduling.absence_not_found";
        public const string InvalidTimeZone = "scheduling.invalid_time_zone";
        public const string InvalidTransition = "scheduling.invalid_transition";
        public const string PastSessionImmutable = "scheduling.past_session_immutable";
        public const string AbsenceAlreadyDecided = "scheduling.absence_already_decided";
    }

    public static class Attendance
    {
        public const string SessionNotFound = "attendance.session_not_found";
        public const string AdjustmentReasonRequired = "attendance.adjustment_reason_required";
        public const string AlreadyFinal = "attendance.already_final";
        public const string CorrectionNotFound = "attendance.correction_not_found";
        public const string CorrectionAlreadyDecided = "attendance.correction_already_decided";
        public const string SelfAdjustmentForbidden = "attendance.self_adjustment_forbidden";
    }

    public static class Reporting
    {
        public const string ExportNotFound = "reporting.export_not_found";
        public const string ExportExpired = "reporting.export_expired";
        public const string ExportSignatureInvalid = "reporting.export_signature_invalid";
        public const string ScheduleNotFound = "reporting.schedule_not_found";
    }

    public static class Notifications
    {
        public const string NotFound = "notifications.not_found";
    }

    public static class Recording
    {
        public const string NotAllowed = "recording.not_allowed";
        public const string NotFound = "recording.not_found";
        public const string InvalidState = "recording.invalid_state";
        public const string DriveDisconnected = "recording.drive_disconnected";
        public const string DriveExpired = "recording.drive_expired";
        public const string DriveStorageFull = "recording.drive_storage_full";
        public const string DriveOAuthInvalid = "recording.drive_oauth_invalid";
    }

    public static class Billing
    {
        public const string PlanLimitReached = "billing.plan_limit_reached";
        public const string FeatureNotInPlan = "billing.feature_not_in_plan";
        public const string PlanNotFound = "billing.plan_not_found";
        public const string SubscriptionNotFound = "billing.subscription_not_found";
        public const string InvalidTransition = "billing.invalid_transition";
        public const string InvoiceNotFound = "billing.invoice_not_found";
        public const string SeatsBelowActiveMembers = "billing.seats_below_active_members";
    }

    public static class Realtime
    {
        public const string TicketInvalid = "realtime.ticket_invalid";
        public const string RoomAccessDenied = "realtime.room_access_denied";
        public const string MediaNotAllowed = "realtime.media_not_allowed";
        public const string WebhookSignatureInvalid = "realtime.webhook_signature_invalid";
    }

    public static class Messaging
    {
        public const string ChannelNotFound = "messaging.channel_not_found";
        public const string MessageNotFound = "messaging.message_not_found";
        public const string NotChannelMember = "messaging.not_channel_member";
        public const string ChannelArchived = "messaging.channel_archived";
        public const string CannotModifyOthersMessage = "messaging.cannot_modify_others_message";
    }

    public static class Feature
    {
        public const string Disabled = "feature.disabled";
    }

    public static class RateLimit
    {
        public const string Exceeded = "rate_limit.exceeded";
    }

    public static class Cache
    {
        public const string Error = "cache.error";
    }

    public static class Ping
    {
        public const string NotFound = "ping.not_found";
    }
}
