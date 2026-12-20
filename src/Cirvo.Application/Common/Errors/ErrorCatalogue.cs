using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Errors;

/// <summary>
/// Every user-facing error code with its English and Arabic text. API responses carry only the stable code;
/// the localizer looks the text up here based on the request culture.
/// </summary>
public static class ErrorCatalogue
{
    public static readonly IReadOnlyDictionary<string, ErrorText> Entries = new Dictionary<string, ErrorText>(StringComparer.Ordinal)
    {
        ["server.error"] = new ErrorText("Something went wrong on our side. Please try again.", "حدث خطأ من جانبنا. حاول مرة أخرى."),
        ["server.unavailable"] = new ErrorText("The service is temporarily unavailable. Please try again shortly.", "الخدمة غير متاحة مؤقت\u064bا. حاول بعد قليل."),
        ["validation.failed"] = new ErrorText("Some of the information you entered is not valid.", "بعض المعلومات التي أدخلتها غير صحيحة."),
        ["auth.unauthenticated"] = new ErrorText("Please sign in to continue.", "يرجى تسجيل الدخول للمتابعة."),
        ["auth.forbidden"] = new ErrorText("You do not have permission to do this.", "ليست لديك صلاحية للقيام بذلك."),
        ["auth.invalid_credentials"] = new ErrorText("The phone number or password is not correct.", "رقم الهاتف أو كلمة المرور غير صحيحة."),
        ["auth.too_many_attempts"] = new ErrorText("Too many attempts. Please wait a moment and try again.", "محاولات كثيرة. انتظر قليل\u064bا ثم حاول مرة أخرى."),
        ["auth.session_expired"] = new ErrorText("Your session has expired. Please sign in again.", "انتهت جلستك. يرجى تسجيل الدخول مرة أخرى."),
        ["auth.otp_invalid"] = new ErrorText("That code is not correct.", "الرمز غير صحيح."),
        ["auth.otp_expired"] = new ErrorText("That code has expired. Request a new one.", "انتهت صلاحية الرمز. اطلب رمز\u064bا جديد\u064bا."),
        ["auth.otp_locked"] = new ErrorText("Too many incorrect codes. Request a new code.", "محاولات خاطئة كثيرة. اطلب رمز\u064bا جديد\u064bا."),
        ["auth.reset_token_invalid"] = new ErrorText("This password reset link or token is invalid or has expired.", "رمز إعادة تعيين كلمة المرور غير صالح أو منتهي الصلاحية."),
        ["auth.password_too_weak"] = new ErrorText("Choose a longer password that meets the requirements.", "اختر كلمة مرور أطول تستوفي الشروط."),
        ["auth.phone_in_use"] = new ErrorText("That phone number cannot be used.", "لا يمكن استخدام رقم الهاتف هذا."),
        ["auth.session_not_found"] = new ErrorText("Session not found.", "الجلسة غير موجودة."),
        ["auth.member_not_found"] = new ErrorText("Member not found.", "العضو غير موجود."),
        ["auth.reason_required"] = new ErrorText("A reason is required for this action.", "السبب مطلوب لهذا الإجراء."),
        ["tenant.not_resolved"] = new ErrorText("No organization was selected for this request.", "لم يتم تحديد مؤسسة لهذا الطلب."),
        ["org.pending_approval"] = new ErrorText("Your company is still waiting for admin approval.", "شركتك لا تزال في انتظار موافقة المسؤول."),
        ["org.rejected"] = new ErrorText("Your company's registration was not approved.", "لم تتم الموافقة على تسجيل شركتك."),
        ["org.suspended"] = new ErrorText("This organization is suspended. Contact support.", "هذه المؤسسة موقوفة. تواصل مع الدعم."),
        ["org.read_only"] = new ErrorText("This organization is read-only right now.", "هذه المؤسسة للقراءة فقط حالي\u064bا."),
        ["org.not_found"] = new ErrorText("Organization not found.", "المؤسسة غير موجودة."),
        ["org.team_not_found"] = new ErrorText("Team not found.", "الفريق غير موجود."),
        ["org.cannot_create_content"] = new ErrorText("This organization must be active or in trial to create content.", "يجب أن تكون المؤسسة نشطة أو في فترة تجريبية لإنشاء محتوى."),
        ["platform.registration_not_found"] = new ErrorText("Registration request not found.", "طلب التسجيل غير موجود."),
        ["platform.registration_already_reviewed"] = new ErrorText("This registration request has already been reviewed.", "تمت مراجعة طلب التسجيل هذا بالفعل."),
        ["platform.self_approval_forbidden"] = new ErrorText("You cannot approve your own registration request.", "لا يمكنك الموافقة على طلب التسجيل الخاص بك."),
        ["platform.setting_not_found"] = new ErrorText("Platform setting not found.", "إعداد المنصة غير موجود."),
        ["workspace.not_found"] = new ErrorText("Workspace not found.", "مساحة العمل غير موجودة."),
        ["workspace.room_not_found"] = new ErrorText("Room not found.", "الغرفة غير موجودة."),
        ["workspace.map_version_not_found"] = new ErrorText("Map version not found.", "إصدار الخريطة غير موجود."),
        ["workspace.map_schema_invalid"] = new ErrorText("The map definition does not match the required schema.", "تعريف الخريطة لا يطابق المخطط المطلوب."),
        ["workspace.guest_join_request_not_found"] = new ErrorText("Guest join request not found.", "طلب انضمام الضيف غير موجود."),
        ["link.invalid"] = new ErrorText("This link can't be used.", "لا يمكن استخدام هذا الرابط."),
        ["link.cap_reached"] = new ErrorText("This link has reached its limit.", "وصل هذا الرابط إلى حده الأقصى."),
        ["link.approval_required"] = new ErrorText("Waiting for the host to let you in.", "في انتظار سماح المضيف لك بالدخول."),
        ["invitation.invalid"] = new ErrorText("This invitation can't be used.", "لا يمكن استخدام هذه الدعوة."),
        ["invitation.duplicate_phone"] = new ErrorText("This phone number already has a pending invitation.", "لهذا الرقم دعوة معلقة بالفعل."),
        ["scheduling.rule_not_found"] = new ErrorText("Schedule rule not found.", "قاعدة الجدول غير موجودة."),
        ["scheduling.session_not_found"] = new ErrorText("Scheduled session not found.", "الجلسة المجدولة غير موجودة."),
        ["scheduling.holiday_not_found"] = new ErrorText("Holiday not found.", "العطلة غير موجودة."),
        ["scheduling.absence_not_found"] = new ErrorText("Absence request not found.", "طلب الغياب غير موجود."),
        ["scheduling.invalid_time_zone"] = new ErrorText("The specified time zone is not valid.", "المنطقة الزمنية المحددة غير صالحة."),
        ["scheduling.invalid_transition"] = new ErrorText("This session cannot transition to the requested status.", "لا يمكن نقل هذه الجلسة إلى الحالة المطلوبة."),
        ["scheduling.past_session_immutable"] = new ErrorText("Past or finalized sessions cannot be modified.", "لا يمكن تعديل الجلسات الماضية أو النهائية."),
        ["scheduling.absence_already_decided"] = new ErrorText("This absence request has already been decided.", "تم البت في طلب الغياب هذا بالفعل."),
        ["attendance.session_not_found"] = new ErrorText("Session not found.", "الجلسة غير موجودة."),
        ["attendance.adjustment_reason_required"] = new ErrorText("A reason is required to change attendance.", "السبب مطلوب لتعديل الحضور."),
        ["attendance.already_final"] = new ErrorText("This attendance record is final.", "سجل الحضور هذا نهائي."),
        ["attendance.correction_not_found"] = new ErrorText("Correction request not found.", "طلب التصحيح غير موجود."),
        ["attendance.correction_already_decided"] = new ErrorText("This correction request has already been decided.", "تم البت في طلب التصحيح هذا بالفعل."),
        ["attendance.self_adjustment_forbidden"] = new ErrorText("You cannot directly adjust your own attendance.", "لا يمكنك تعديل حضورك بنفسك."),
        ["reporting.export_not_found"] = new ErrorText("Export job not found.", "مهمة التصدير غير موجودة."),
        ["reporting.export_expired"] = new ErrorText("This export link has expired.", "انتهت صلاحية رابط التصدير هذا."),
        ["reporting.export_signature_invalid"] = new ErrorText("This export link is not valid.", "رابط التصدير هذا غير صالح."),
        ["reporting.schedule_not_found"] = new ErrorText("Report schedule not found.", "جدول التقارير غير موجود."),
        ["notifications.not_found"] = new ErrorText("Notification not found.", "الإشعار غير موجود."),
        ["recording.not_allowed"] = new ErrorText("Recording is not allowed here.", "التسجيل غير مسموح هنا."),
        ["recording.drive_disconnected"] = new ErrorText("Google Drive is not connected.", "Google Drive غير متصل."),
        ["recording.drive_storage_full"] = new ErrorText("Drive storage is full. Free up space, then retry.", "مساحة Drive ممتلئة. أفرغ بعض المساحة ثم أعد المحاولة."),
        ["billing.plan_limit_reached"] = new ErrorText("Your plan limit has been reached.", "تم الوصول إلى حد خطتك."),
        ["billing.feature_not_in_plan"] = new ErrorText("This feature is not included in your plan.", "هذه الميزة غير مشمولة في خطتك."),
        ["feature.disabled"] = new ErrorText("This feature is not available.", "هذه الميزة غير متاحة."),
        ["rate_limit.exceeded"] = new ErrorText("Too many requests. Please slow down.", "طلبات كثيرة. يرجى التمهل."),
        ["cache.error"] = new ErrorText("Something went wrong on our side. Please try again.", "حدث خطأ من جانبنا. حاول مرة أخرى."),
        ["ping.not_found"] = new ErrorText("Ping not found.", "لم يتم العثور على الطلب.")
    };

    public static bool IsKnown(string code) => Entries.ContainsKey(code);
}
