namespace Cirvo.Infrastructure.Persistence.Entities;

public sealed class IdempotencyRecord
{
    public Guid TenantId { get; set; }

    public string Key { get; set; } = string.Empty;

    public string RequestName { get; set; } = string.Empty;

    public string ResponseJson { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
