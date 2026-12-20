using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Identity.Entities;
using Cirvo.Domain.Notifications.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Notifications;

/// <summary>
/// Localized (en/ar) multi-channel notification dispatcher (In-App, SMS, Email)
/// honoring user <see cref="NotificationPreference"/> and writing <see cref="NotificationDelivery"/> logs.
/// </summary>
public sealed class NotificationService(
    AppDbContext db,
    ITenantContext tenant,
    ISmsSender smsSender,
    IEmailSender emailSender,
    TimeProvider clock,
    ILogger<NotificationService> logger) : INotificationService
{
    private const int MaxRetries = 2;

    public async Task DispatchAsync(
        UserId recipientUserId,
        NotificationType type,
        string templateKey,
        IReadOnlyDictionary<string, string>? templateArgs = null,
        string? dataJson = null,
        CancellationToken cancellationToken = default)
    {
        if (tenant.TenantId is not { } tid)
        {
            return;
        }

        var user = await db.Set<User>().FirstOrDefaultAsync(u => u.Id == recipientUserId, cancellationToken);
        if (user is null)
        {
            return;
        }

        var orgId = new OrganizationId(tid.Value);
        var org = await db.Set<Organization>().FirstOrDefaultAsync(o => o.Id == orgId, cancellationToken);
        var language = string.IsNullOrWhiteSpace(user.PreferredLanguage) ? (org?.Language ?? "en") : user.PreferredLanguage;

        var pref = await db.Set<NotificationPreference>()
            .FirstOrDefaultAsync(p => p.UserId == recipientUserId && p.Type == type, cancellationToken);

        var sendInApp = pref?.InApp ?? true;
        var sendSms = pref?.Sms ?? (type is NotificationType.InvitationReceived or NotificationType.OtpCode);
        var sendEmail = pref?.Email ?? (type is NotificationType.DailySummary or NotificationType.TrialEnding or NotificationType.UploadFailed);

        var (title, body) = RenderTemplate(templateKey, language, templateArgs);
        var now = clock.GetUtcNow();

        Notification? notification = null;
        if (sendInApp)
        {
            notification = Notification.Create(recipientUserId, type, title, body, dataJson);
            db.Set<Notification>().Add(notification);

            var inAppDelivery = NotificationDelivery.Queue(notification.Id, NotificationChannel.InApp, recipientUserId.Value.ToString(), templateKey);
            inAppDelivery.MarkSent("in-app", notification.Id.Value.ToString(), now);
            inAppDelivery.MarkDelivered();
            db.Set<NotificationDelivery>().Add(inAppDelivery);
        }

        if (sendSms && !string.IsNullOrWhiteSpace(user.PhoneE164))
        {
            var smsDelivery = NotificationDelivery.Queue(notification?.Id, NotificationChannel.Sms, user.PhoneE164, templateKey);
            db.Set<NotificationDelivery>().Add(smsDelivery);
            await SendWithRetryAsync(
                smsDelivery,
                "sms",
                () => smsSender.SendAsync(user.PhoneE164, $"{title}: {body}", cancellationToken),
                now);
        }

        if (sendEmail && !string.IsNullOrWhiteSpace(user.PhoneE164))
        {
            var destination = $"{user.PhoneE164.TrimStart('+')}@notifications.cirvo.local";
            var emailDelivery = NotificationDelivery.Queue(notification?.Id, NotificationChannel.Email, destination, templateKey);
            db.Set<NotificationDelivery>().Add(emailDelivery);
            await SendWithRetryAsync(
                emailDelivery,
                "email",
                () => emailSender.SendAsync(destination, title, body, cancellationToken),
                now);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DispatchManyAsync(
        IEnumerable<UserId> recipientUserIds,
        NotificationType type,
        string templateKey,
        IReadOnlyDictionary<string, string>? templateArgs = null,
        string? dataJson = null,
        CancellationToken cancellationToken = default)
    {
        foreach (var userId in recipientUserIds.Distinct())
        {
            await DispatchAsync(userId, type, templateKey, templateArgs, dataJson, cancellationToken);
        }
    }

    private async Task SendWithRetryAsync(NotificationDelivery delivery, string provider, Func<Task> action, DateTimeOffset now)
    {
        for (var attempt = 0; attempt <= MaxRetries; attempt++)
        {
            try
            {
                await action();
                delivery.MarkSent(provider, Guid.CreateVersion7().ToString("N"), now);
                return;
            }
            catch (Exception ex)
            {
                delivery.MarkFailed(ex.GetType().Name);
                logger.LogWarning(ex, "Notification delivery {DeliveryId} failed on attempt {Attempt}", delivery.Id, attempt + 1);
            }
        }
    }

    public static (string Title, string Body) RenderTemplate(
        string templateKey,
        string language,
        IReadOnlyDictionary<string, string>? args)
    {
        var isArabic = language.StartsWith("ar", StringComparison.OrdinalIgnoreCase);
        var (titleTemplate, bodyTemplate) = (templateKey, isArabic) switch
        {
            ("invitation", false) => ("Workspace invitation", "You have been invited to join {org}."),
            ("invitation", true) => ("دعوة لمساحة العمل", "تمت دعوتك للانضمام إلى {org}."),
            ("otp", false) => ("Verification code", "Your verification code is {code}."),
            ("otp", true) => ("رمز التحقق", "رمز التحقق الخاص بك هو {code}."),
            ("schedule.changed", false) => ("Schedule updated", "Schedule '{name}' was {change}."),
            ("schedule.changed", true) => ("تم تحديث الجدول", "تم تعديل الجدول '{name}' ({change})."),
            ("attendance.correction_decided", false) => ("Correction request decided", "Your attendance correction was {decision} ({status})."),
            ("attendance.correction_decided", true) => ("قرار طلب التصحيح", "تم البت في طلب تصحيح الحضور: {decision} ({status})."),
            ("attendance.lateness_alert", false) => ("Lateness alert", "You joined '{session}' {minutes} min after the grace window."),
            ("attendance.lateness_alert", true) => ("تنبيه تأخر", "انضممت إلى '{session}' متأخرًا بـ {minutes} دقيقة عن فترة السماح."),
            ("recording.upload_failed", false) => ("Recording upload failed", "Uploading recording '{name}' failed. Please retry."),
            ("recording.upload_failed", true) => ("فشل رفع التسجيل", "فشل رفع التسجيل '{name}'. يرجى إعادة المحاولة."),
            ("reporting.daily_summary", false) => ("Daily attendance summary", "Attendance summary for {date}: {present}/{expected} present ({rate}%)."),
            ("reporting.daily_summary", true) => ("ملخص الحضور اليومي", "ملخص الحضور ليوم {date}: حضر {present} من {expected} ({rate}%)."),
            ("billing.trial_ending", false) => ("Trial ending soon", "Your organization trial ends in {days} days."),
            ("billing.trial_ending", true) => ("قرب انتهاء الفترة التجريبية", "تنتهي الفترة التجريبية لمؤسستك خلال {days} أيام."),
            _ => ("Cirvo notification", "You have a new update."),
        };

        if (args is null || args.Count == 0)
        {
            return (titleTemplate, bodyTemplate);
        }

        foreach (var (key, value) in args)
        {
            var token = "{" + key + "}";
            titleTemplate = titleTemplate.Replace(token, value, StringComparison.Ordinal);
            bodyTemplate = bodyTemplate.Replace(token, value, StringComparison.Ordinal);
        }

        return (titleTemplate, bodyTemplate);
    }
}
