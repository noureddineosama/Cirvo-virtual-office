namespace Cirvo.Application.Common.Models;

/// <summary>Configurable authentication and OTP policy parameters with production-safe defaults from the roadmap.</summary>
public sealed class AuthPolicySettings
{
    public const string SectionName = "Auth";

    public int AccessTokenMinutes { get; set; } = 10;

    public int RefreshTokenDays { get; set; } = 30;

    public int DefaultIdleTimeoutMinutes { get; set; } = 30;

    public int OtpTtlMinutes { get; set; } = 5;

    public int OtpMaxAttempts { get; set; } = 5;

    public int OtpResendCooldownSeconds { get; set; } = 60;

    public int ResetTokenMinutes { get; set; } = 5;

    public int LoginRateLimitPerPhone { get; set; } = 10;

    public int LoginRateLimitPerIp { get; set; } = 30;

    public int LoginRateLimitPerDevice { get; set; } = 15;

    public int LoginRateLimitWindowMinutes { get; set; } = 15;

    public int AccountLockoutThreshold { get; set; } = 10;

    public int AccountLockoutMinutes { get; set; } = 15;

    public int OtpRateLimitPerPhone { get; set; } = 5;

    public int OtpRateLimitPerIp { get; set; } = 20;

    public int OtpRateLimitPerDevice { get; set; } = 10;

    public int OtpRateLimitWindowMinutes { get; set; } = 15;
}
