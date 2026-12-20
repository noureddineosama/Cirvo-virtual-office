namespace Cirvo.Application.Common.Models;

public sealed record RateLimitResult(bool Allowed, int Remaining, TimeSpan RetryAfter);
