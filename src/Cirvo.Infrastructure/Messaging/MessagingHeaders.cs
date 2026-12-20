namespace Cirvo.Infrastructure.Messaging;

/// <summary>Envelope header names stamped on every outgoing integration event (roadmap section 4: tenant travels with the message).</summary>
public static class MessagingHeaders
{
    public const string TenantId = "x-tenant-id";
    public const string CorrelationId = "x-correlation-id";
    public const string UserId = "x-user-id";
}
