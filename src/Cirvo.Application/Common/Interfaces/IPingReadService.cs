using Cirvo.Application.Features.Pings;

namespace Cirvo.Application.Common.Interfaces;

public interface IPingReadService
{
    Task<PingDto?> FindAsync(Guid id, CancellationToken cancellationToken);
}
