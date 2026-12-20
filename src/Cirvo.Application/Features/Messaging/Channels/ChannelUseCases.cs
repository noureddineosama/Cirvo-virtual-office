using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Messaging;

public sealed record CreateChannelCommand(
    ChannelKind Kind,
    string? Name = null,
    TeamId? TeamId = null,
    IReadOnlyList<MemberId>? InitialMemberIds = null) : ICommand<ChannelDto>, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

public sealed class CreateChannelCommandValidator : AbstractValidator<CreateChannelCommand>
{
    public CreateChannelCommandValidator()
    {
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.Name).MaximumLength(120);
        RuleFor(x => x.Name).NotEmpty().When(x => x.Kind != ChannelKind.Direct);
    }
}

internal sealed class CreateChannelCommandHandler(
    IMessagingStore store,
    ICurrentUser currentUser,
    IAuditTrail auditTrail) : ICommandHandler<CreateChannelCommand, ChannelDto>
{
    public async Task<Result<ChannelDto>> Handle(CreateChannelCommand request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var channel = Channel.Create(request.Kind, request.Name?.Trim(), request.TeamId);
        store.AddChannel(channel);
        store.AddChannelMember(channel.AddMember(actor.Id));

        if (request.InitialMemberIds is { Count: > 0 })
        {
            foreach (var memberId in request.InitialMemberIds.Distinct().Where(m => m != actor.Id))
            {
                store.AddChannelMember(channel.AddMember(memberId));
            }
        }

        auditTrail.Record(AuditCategory.Access, "chat.channel_created", "Channel", channel.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);

        return new ChannelDto(channel.Id.Value, channel.Kind.ToString(), channel.Name, channel.TeamId?.Value, channel.IsArchived, channel.Members.Count, 0);
    }
}

public sealed record ListChannelsQuery : IQuery<IReadOnlyList<ChannelDto>>, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

internal sealed class ListChannelsQueryHandler(
    IMessagingStore store,
    ICurrentUser currentUser) : IQueryHandler<ListChannelsQuery, IReadOnlyList<ChannelDto>>
{
    public async Task<Result<IReadOnlyList<ChannelDto>>> Handle(ListChannelsQuery request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var channels = await store.ListVisibleChannelsAsync(actor.Id, cancellationToken);
        var result = new List<ChannelDto>(channels.Count);
        foreach (var c in channels)
        {
            var membership = c.Members.FirstOrDefault(m => m.MemberId == actor.Id);
            var unread = await store.CountUnreadMessagesAsync(c.Id, membership?.LastReadAt, cancellationToken);
            result.Add(new ChannelDto(c.Id.Value, c.Kind.ToString(), c.Name, c.TeamId?.Value, c.IsArchived, c.Members.Count, unread));
        }

        return result;
    }
}

public sealed record AddChannelMemberCommand(ChannelId ChannelId, MemberId MemberId)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

internal sealed class AddChannelMemberCommandHandler(
    IMessagingStore store,
    ICurrentUser currentUser) : ICommandHandler<AddChannelMemberCommand>
{
    public async Task<Result> Handle(AddChannelMemberCommand request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var channel = await store.FindChannelByIdAsync(request.ChannelId, cancellationToken);
        if (channel is null)
        {
            return Error.NotFound(ErrorCodes.Messaging.ChannelNotFound, "Channel not found.");
        }

        if (channel.IsArchived)
        {
            return Error.Conflict(ErrorCodes.Messaging.ChannelArchived, "Channel is archived.");
        }

        var isMember = channel.Kind == ChannelKind.Public
            || channel.Members.Any(m => m.MemberId == actor.Id)
            || currentUser.HasPermission(Permissions.MessagingManage);
        if (!isMember)
        {
            return Error.Forbidden(ErrorCodes.Messaging.NotChannelMember, "You are not a member of this channel.");
        }

        if (!channel.Members.Any(m => m.MemberId == request.MemberId))
        {
            store.AddChannelMember(channel.AddMember(request.MemberId));
            await store.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}

public sealed record ArchiveChannelCommand(ChannelId ChannelId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.MessagingManage;
}

internal sealed class ArchiveChannelCommandHandler(
    IMessagingStore store,
    IAuditTrail auditTrail,
    TimeProvider clock) : ICommandHandler<ArchiveChannelCommand>
{
    public async Task<Result> Handle(ArchiveChannelCommand request, CancellationToken cancellationToken)
    {
        var channel = await store.FindChannelByIdAsync(request.ChannelId, cancellationToken);
        if (channel is null)
        {
            return Error.NotFound(ErrorCodes.Messaging.ChannelNotFound, "Channel not found.");
        }

        channel.Archive(clock.GetUtcNow());
        auditTrail.Record(AuditCategory.Access, "chat.channel_archived", "Channel", channel.Id.Value.ToString());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
