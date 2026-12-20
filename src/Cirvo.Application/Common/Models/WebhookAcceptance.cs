namespace Cirvo.Application.Common.Models;

public enum WebhookAcceptance
{
    Accepted,

    /// <summary>The provider sent this event before; it is acknowledged (2xx) but processed only once.</summary>
    Duplicate,
}
