namespace Cirvo.Application.Features.Auth;

public sealed record VerifyOtpResult(string ResetToken, DateTimeOffset ExpiresAt);
