using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Tenancy;

internal sealed class IdempotencyKeyAccessor : IIdempotencyKeyAccessor
{
    public string? Key { get; set; }
}
