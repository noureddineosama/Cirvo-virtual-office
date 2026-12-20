using System.Net;

namespace Cirvo.Application.Common.Models;

/// <summary>Structured failure raised by <c>IGoogleDriveClient</c> or <c>IGoogleOAuthService</c> so the upload state machine can classify retries accurately.</summary>
public sealed class DriveApiException(
    string message,
    HttpStatusCode? statusCode = null,
    string? errorCode = null,
    bool isTransientNetwork = false,
    Exception? innerException = null) : Exception(message, innerException)
{
    public HttpStatusCode? StatusCode { get; } = statusCode;

    public string? ErrorCode { get; } = errorCode;

    public bool IsTransientNetwork { get; } = isTransientNetwork;

    public bool IsAuthRevoked => StatusCode == HttpStatusCode.Unauthorized
        || string.Equals(ErrorCode, "invalid_grant", StringComparison.OrdinalIgnoreCase);

    public bool IsQuotaExceeded => StatusCode == HttpStatusCode.Forbidden
        && (string.Equals(ErrorCode, "storageQuotaExceeded", StringComparison.OrdinalIgnoreCase)
            || string.Equals(ErrorCode, "quotaExceeded", StringComparison.OrdinalIgnoreCase));

    public bool IsRateLimited => StatusCode == HttpStatusCode.TooManyRequests
        || (StatusCode == HttpStatusCode.Forbidden
            && (string.Equals(ErrorCode, "userRateLimitExceeded", StringComparison.OrdinalIgnoreCase)
                || string.Equals(ErrorCode, "rateLimitExceeded", StringComparison.OrdinalIgnoreCase)));

    public bool IsRetryable => IsTransientNetwork
        || IsRateLimited
        || (StatusCode.HasValue && (int)StatusCode.Value >= 500);
}
