namespace Cirvo.Api.Contracts.Auth;

public sealed record LoginRequest(
    string PhoneE164,
    string Password,
    string? DeviceFingerprint = null,
    string? DeviceLabel = null,
    string? TermsVersion = null,
    string? PrivacyVersion = null);

public sealed record AuthTokenResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    int ExpiresInSeconds,
    Guid SessionId);

public sealed record ForgotPasswordRequest(
    string PhoneE164,
    string? DeviceFingerprint = null);

public sealed record VerifyOtpRequest(
    string PhoneE164,
    string Code);

public sealed record VerifyOtpResponse(
    string ResetToken,
    DateTimeOffset ExpiresAt);

public sealed record ResetPasswordRequest(
    string ResetToken,
    string NewPassword);

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword);

public sealed record RequestPhoneChangeOtpRequest(
    string NewPhoneE164,
    string CurrentPassword);

public sealed record ChangePhoneRequest(
    string NewPhoneE164,
    string CurrentPassword,
    string OtpCode);

public sealed record SessionResponse(
    Guid Id,
    string? UserAgent,
    string? IpAddress,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastSeenAt,
    DateTimeOffset ExpiresAt,
    bool IsCurrent);
