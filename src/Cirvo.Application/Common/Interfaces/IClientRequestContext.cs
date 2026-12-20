namespace Cirvo.Application.Common.Interfaces;

/// <summary>Ambient client network and device metadata for the current request.</summary>
public interface IClientRequestContext
{
    string? IpAddress { get; }

    string? UserAgent { get; }

    string? DeviceFingerprint { get; }
}
