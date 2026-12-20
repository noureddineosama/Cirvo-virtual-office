using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Cirvo.Infrastructure.Email;

/// <summary>Non-production email sink that logs outbound messages without hitting an external SMTP server.</summary>
public sealed class FakeEmailSender(ILogger<FakeEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken)
    {
        logger.LogInformation("FakeEmailSender delivered email to {Recipient} with subject {Subject}", toAddress, subject);
        return Task.CompletedTask;
    }
}
