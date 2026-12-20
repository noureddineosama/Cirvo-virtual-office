using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Pings;
using Cirvo.Domain.Pings.ValueObjects;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

/// <summary>Read side of the Ping feature: projects straight to the DTO without tracking.</summary>
internal sealed class PingReadService(AppDbContext db) : IPingReadService
{
    public Task<PingDto?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.PingRecords.AsNoTracking()
            .Where(p => p.Id == new PingId(id))
            .Select(p => new PingDto(p.Id.Value, p.Message))
            .FirstOrDefaultAsync(cancellationToken);
}
