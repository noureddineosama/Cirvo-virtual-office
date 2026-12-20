namespace Cirvo.Application.Common.Interfaces;

public interface IIdempotencyKeyAccessor
{
    string? Key { get; set; }
}
