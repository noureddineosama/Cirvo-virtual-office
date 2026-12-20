using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Api.Common;

internal sealed class HttpClientRequestContext(IHttpContextAccessor httpContextAccessor) : IClientRequestContext
{
    private const string DeviceFingerprintHeader = "X-Device-Fingerprint";

    public string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent => httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();

    public string? DeviceFingerprint => httpContextAccessor.HttpContext?.Request.Headers[DeviceFingerprintHeader].FirstOrDefault();
}
