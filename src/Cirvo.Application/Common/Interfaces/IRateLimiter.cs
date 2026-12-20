using Cirvo.Application.Common.Models;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Sliding-window limiter shared by all API instances (OTP, login, abuse protection; Phase 2).</summary>
public interface IRateLimiter
{
    /// <param name="key">Caller-composed, e.g. <c>otp:phone:+201000000001</c>. Tenant-owned keys must use <c>TenantKeys</c>.</param>
    Task<RateLimitResult> TryAcquireAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default);
}
