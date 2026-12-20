using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Tenancy;

internal sealed class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; set; } = Guid.NewGuid().ToString("N");
}
