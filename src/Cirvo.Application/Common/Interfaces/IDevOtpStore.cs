namespace Cirvo.Application.Common.Interfaces;

/// <summary>Non-production helper that stores the last OTP sent to each phone number for the staging sandbox and automated tests.</summary>
public interface IDevOtpStore
{
    void Record(string phoneE164, string code, string message);

    DevOtpRecord? GetLast(string phoneE164);
}

public sealed record DevOtpRecord(string PhoneE164, string Code, string Message, DateTimeOffset SentAt);
