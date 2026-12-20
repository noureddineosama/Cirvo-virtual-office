namespace Cirvo.Application.Common.Interfaces;

/// <summary>Sends one email. Providers (and the non-production fake sink) live in Infrastructure.</summary>
public interface IEmailSender
{
    Task SendAsync(string toAddress, string subject, string body, CancellationToken cancellationToken);
}
