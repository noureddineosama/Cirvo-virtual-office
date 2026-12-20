using Cirvo.Api.Contracts.Common;
using Cirvo.Application.Common.Models;
using Cirvo.Application.Features.Auth;

namespace Cirvo.Api.Contracts.Auth;

/// <summary>Compile-time request/response DTO mappings for <see cref="Controllers.AuthController"/>.</summary>
internal static class AuthMappings
{
    public static LoginCommand ToCommand(this LoginRequest request) =>
        new(request.PhoneE164, request.Password, request.DeviceFingerprint, request.DeviceLabel, request.TermsVersion, request.PrivacyVersion);

    public static ForgotPasswordCommand ToCommand(this ForgotPasswordRequest request) =>
        new(request.PhoneE164, request.DeviceFingerprint);

    public static VerifyOtpCommand ToCommand(this VerifyOtpRequest request) =>
        new(request.PhoneE164, request.Code);

    public static ResetPasswordCommand ToCommand(this ResetPasswordRequest request) =>
        new(request.ResetToken, request.NewPassword);

    public static ChangePasswordCommand ToCommand(this ChangePasswordRequest request) =>
        new(request.CurrentPassword, request.NewPassword);

    public static RequestPhoneChangeOtpCommand ToCommand(this RequestPhoneChangeOtpRequest request) =>
        new(request.NewPhoneE164, request.CurrentPassword);

    public static ChangePhoneCommand ToCommand(this ChangePhoneRequest request) =>
        new(request.NewPhoneE164, request.CurrentPassword, request.OtpCode);

    public static AuthTokenResponse ToResponse(this LoginResult result) =>
        new(result.AccessToken, result.AccessTokenExpiresAt, result.ExpiresInSeconds, result.SessionId.Value);

    public static VerifyOtpResponse ToResponse(this VerifyOtpResult result) =>
        new(result.ResetToken, result.ExpiresAt);

    public static CursorPageResponse<SessionResponse> ToResponse(this CursorPage<SessionSummaryDto> page) =>
        new(
            page.Items.Select(s => new SessionResponse(
                s.Id,
                s.UserAgent,
                s.IpAddress,
                s.CreatedAt,
                s.LastSeenAt,
                s.ExpiresAt,
                s.IsCurrent)).ToList(),
            page.NextCursor);
}
