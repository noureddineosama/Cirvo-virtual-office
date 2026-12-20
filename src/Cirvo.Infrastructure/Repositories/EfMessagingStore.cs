using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Tenancy.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Repositories;

internal sealed class EfMessagingStore(AppDbContext db) : IMessagingStore
{
    public Task<OrganizationMember?> GetMemberByUserIdAsync(UserId userId, CancellationToken cancellationToken = default) =>
        db.Set<OrganizationMember>()
            .FirstOrDefaultAsync(m => m.UserId == userId && m.Status == MembershipStatus.Active, cancellationToken);

    public async Task<IReadOnlyList<Channel>> ListVisibleChannelsAsync(MemberId memberId, CancellationToken cancellationToken = default) =>
        await db.Set<Channel>()
            .Include(c => c.Members)
            .Where(c => c.ArchivedAt == null && (c.Kind == ChannelKind.Public || c.Members.Any(m => m.MemberId == memberId)))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Channel?> FindChannelByIdAsync(ChannelId id, CancellationToken cancellationToken = default) =>
        db.Set<Channel>()
            .Include(c => c.Members)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Message>> ListMessagesAsync(ChannelId channelId, DateTimeOffset? beforeUtc, int limit, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Message>()
            .Where(m => m.ChannelId == channelId && m.DeletedAt == null);

        if (beforeUtc is { } before)
        {
            query = query.Where(m => m.SentAt < before);
        }

        return await query
            .OrderByDescending(m => m.SentAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public Task<Message?> FindMessageByIdAsync(ChannelId channelId, MessageId messageId, CancellationToken cancellationToken = default) =>
        db.Set<Message>()
            .FirstOrDefaultAsync(m => m.ChannelId == channelId && m.Id == messageId, cancellationToken);

    public Task<int> CountUnreadMessagesAsync(ChannelId channelId, DateTimeOffset? lastReadAt, CancellationToken cancellationToken = default)
    {
        var query = db.Set<Message>().Where(m => m.ChannelId == channelId && m.DeletedAt == null);
        if (lastReadAt is { } readAt)
        {
            query = query.Where(m => m.SentAt > readAt);
        }

        return query.CountAsync(cancellationToken);
    }

    public void AddChannel(Channel channel) => db.Set<Channel>().Add(channel);

    public void AddChannelMember(ChannelMember member) => db.Set<ChannelMember>().Add(member);

    public void AddMessage(Message message) => db.Set<Message>().Add(message);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
