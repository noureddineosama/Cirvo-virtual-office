namespace Cirvo.Infrastructure.Realtime;

public sealed class LiveKitOptions
{
    public const string SectionName = "LiveKit";

    public string ServerUrl { get; set; } = "ws://localhost:7880";

    public string ApiKey { get; set; } = "devkey";

    public string ApiSecret { get; set; } = "devsecret-minimum-32-bytes-for-hs256-signing";
}
