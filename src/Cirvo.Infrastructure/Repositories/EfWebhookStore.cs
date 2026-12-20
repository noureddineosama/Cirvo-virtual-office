using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Platform.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfWebhookStore(AppDbContext db) : IWebhookStore
{
    public async Task<bool> TryAddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        db.Add(webhookEvent);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(webhookEvent).State = EntityState.Detached;
            return false;
        }
    }

    public Task<WebhookEvent?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        db.Set<WebhookEvent>().FirstOrDefaultAsync(e => e.Id == new WebhookEventId(id), cancellationToken);

    public Task SaveAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListUnprocessedAsync(DateTimeOffset receivedBefore, int take, CancellationToken cancellationToken) =>
        await db.Set<WebhookEvent>().AsNoTracking()
            .Where(e => (e.Status == WebhookStatus.Received || e.Status == WebhookStatus.Failed) && e.ReceivedAt < receivedBefore)
            .OrderBy(e => e.ReceivedAt)
            .Take(take)
            .Select(e => e.Id.Value)
            .ToListAsync(cancellationToken);
}
