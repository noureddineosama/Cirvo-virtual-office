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
        ["auth.password_too_weak"] = new ErrorText("Choose a longer password that meets the requirements.", "اختر كلمة مرور أطول تستوفي الشروط."),
        ["tenant.not_resolved"] = new ErrorText("No organization was selected for this request.", "لم يتم تحديد مؤسسة لهذا الطلب."),
        ["org.pending_approval"] = new ErrorText("Your company is still waiting for admin approval.", "شركتك لا تزال في انتظار موافقة المسؤول."),
        ["org.rejected"] = new ErrorText("Your company's registration was not approved.", "لم تتم الموافقة على تسجيل شركتك."),
        ["org.suspended"] = new ErrorText("This organization is suspended. Contact support.", "هذه المؤسسة موقوفة. تواصل مع الدعم."),
        ["org.read_only"] = new ErrorText("This organization is read-only right now.", "هذه المؤسسة للقراءة فقط حالي\u064bا."),
        ["link.invalid"] = new ErrorText("This link can't be used.", "لا يمكن استخدام هذا الرابط."),
        ["link.cap_reached"] = new ErrorText("This link has reached its limit.", "وصل هذا الرابط إلى حده الأقصى."),
        ["link.approval_required"] = new ErrorText("Waiting for the host to let you in.", "في انتظار سماح المضيف لك بالدخول."),
        ["invitation.invalid"] = new ErrorText("This invitation can't be used.", "لا يمكن استخدام هذه الدعوة."),
        ["invitation.duplicate_phone"] = new ErrorText("This phone number already has a pending invitation.", "لهذا الرقم دعوة معلقة بالفعل."),
        ["attendance.session_not_found"] = new ErrorText("Session not found.", "الجلسة غير موجودة."),
        ["attendance.adjustment_reason_required"] = new ErrorText("A reason is required to change attendance.", "السبب مطلوب لتعديل الحضور."),
        ["attendance.already_final"] = new ErrorText("This attendance record is final.", "سجل الحضور هذا نهائي."),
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
