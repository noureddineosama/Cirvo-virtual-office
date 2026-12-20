namespace Cirvo.Application.Common.Interfaces;

/// <summary>Sends one SMS. Providers (and the non-production fake sink) live in Infrastructure; callers never see which one.</summary>
public interface ISmsSender
{
    /// <param name="phoneE164">Destination in E.164 format, for example <c>+201000000001</c>.</param>
    /// <param name="message">Full message text.</param>
    Task SendAsync(string phoneE164, string message, CancellationToken cancellationToken);
}
