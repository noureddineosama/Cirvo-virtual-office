using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Sms;

/// <summary>Low-level SMS transport wrapped by <see cref="GuardedSmsSender"/>.</summary>
public interface ISmsTransport
{
    Task DeliverAsync(string phoneE164, string message, CancellationToken cancellationToken);
}

/// <summary>Non-production fake SMS sink that logs delivery without calling an external provider.</summary>
internal sealed class FakeSmsTransport(ILogger<FakeSmsTransport> logger) : ISmsTransport
{
    public Task DeliverAsync(string phoneE164, string message, CancellationToken cancellationToken)
    {
        // Never log the OTP body itself in structured logs.
        logger.LogInformation("Fake SMS sink delivered message to {PhoneSuffix}", phoneE164.Length > 4 ? phoneE164[^4..] : "****");
        return Task.CompletedTask;
    }
}
