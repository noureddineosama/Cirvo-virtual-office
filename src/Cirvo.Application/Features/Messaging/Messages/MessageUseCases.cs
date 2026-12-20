using Cirvo.Application.Common.Constants;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Results;
using FluentValidation;

namespace Cirvo.Application.Features.Messaging;

public sealed record SendMessageCommand(ChannelId ChannelId, string Body)
    : ICommand<MessageDto>, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.ChannelId.Value).NotEmpty();
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}

public sealed class SendMessageCommandHandler(
    IMessagingStore store,
    IChatRealtimePublisher realtimePublisher,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<SendMessageCommand, MessageDto>
{
    public async Task<Result<MessageDto>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null || tenantContext.TenantId is not { } tenantId)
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

        var membership = channel.Members.FirstOrDefault(m => m.MemberId == actor.Id);
        if (membership is null)
        {
            if (channel.Kind == ChannelKind.Public)
            {
                membership = channel.AddMember(actor.Id);
                store.AddChannelMember(membership);
            }
            else
            {
                return Error.Forbidden(ErrorCodes.Messaging.NotChannelMember, "You are not a member of this channel.");
            }
        }

        var now = clock.GetUtcNow();
        var message = Message.Send(channel.Id, actor.Id, request.Body.Trim(), now);
        membership.MarkRead(now);
        store.AddMessage(message);
        await store.SaveChangesAsync(cancellationToken);

        await realtimePublisher.PublishMessageAsync(
            new ChatRealtimeEvent(tenantId.Value, channel.Id.Value, message.Id.Value, actor.Id.Value, message.Body, message.SentAt, message.EditedAt, message.IsDeleted),
            cancellationToken);

        return new MessageDto(message.Id.Value, message.ChannelId.Value, message.SenderMemberId.Value, message.Body, message.SentAt, message.EditedAt, message.IsDeleted);
    }
}

public sealed record ListMessagesQuery(ChannelId ChannelId, DateTimeOffset? BeforeUtc = null, int Limit = 50)
    : IQuery<IReadOnlyList<MessageDto>>, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

internal sealed class ListMessagesQueryHandler(
    IMessagingStore store,
    ICurrentUser currentUser) : IQueryHandler<ListMessagesQuery, IReadOnlyList<MessageDto>>
{
    public async Task<Result<IReadOnlyList<MessageDto>>> Handle(ListMessagesQuery request, CancellationToken cancellationToken)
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

        if (channel.Kind != ChannelKind.Public && !channel.Members.Any(m => m.MemberId == actor.Id))
        {
            return Error.Forbidden(ErrorCodes.Messaging.NotChannelMember, "You are not a member of this channel.");
        }

        var messages = await store.ListMessagesAsync(channel.Id, request.BeforeUtc, Math.Clamp(request.Limit, 1, 200), cancellationToken);
        return messages
            .OrderBy(m => m.SentAt)
            .Select(m => new MessageDto(m.Id.Value, m.ChannelId.Value, m.SenderMemberId.Value, m.Body, m.SentAt, m.EditedAt, m.IsDeleted))
            .ToList();
    }
}

public sealed record EditMessageCommand(ChannelId ChannelId, MessageId MessageId, string Body)
    : ICommand<MessageDto>, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

public sealed class EditMessageCommandValidator : AbstractValidator<EditMessageCommand>
{
    public EditMessageCommandValidator()
    {
        RuleFor(x => x.Body).NotEmpty().MaximumLength(4000);
    }
}

internal sealed class EditMessageCommandHandler(
    IMessagingStore store,
    IChatRealtimePublisher realtimePublisher,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<EditMessageCommand, MessageDto>
{
    public async Task<Result<MessageDto>> Handle(EditMessageCommand request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null || tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var message = await store.FindMessageByIdAsync(request.ChannelId, request.MessageId, cancellationToken);
        if (message is null || message.IsDeleted)
        {
            return Error.NotFound(ErrorCodes.Messaging.MessageNotFound, "Message not found.");
        }

        if (message.SenderMemberId != actor.Id)
        {
            return Error.Forbidden(ErrorCodes.Messaging.CannotModifyOthersMessage, "You can only edit your own messages.");
        }

        message.Edit(request.Body, clock.GetUtcNow());
        await store.SaveChangesAsync(cancellationToken);

        await realtimePublisher.PublishMessageAsync(
            new ChatRealtimeEvent(tenantId.Value, message.ChannelId.Value, message.Id.Value, message.SenderMemberId.Value, message.Body, message.SentAt, message.EditedAt, message.IsDeleted),
            cancellationToken);

        return new MessageDto(message.Id.Value, message.ChannelId.Value, message.SenderMemberId.Value, message.Body, message.SentAt, message.EditedAt, message.IsDeleted);
    }
}

public sealed record DeleteMessageCommand(ChannelId ChannelId, MessageId MessageId)
    : ICommand, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

internal sealed class DeleteMessageCommandHandler(
    IMessagingStore store,
    IChatRealtimePublisher realtimePublisher,
    ITenantContext tenantContext,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<DeleteMessageCommand>
{
    public async Task<Result> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
    {
        var actor = await store.GetMemberByUserIdAsync(currentUser.UserId!.Value, cancellationToken);
        if (actor is null || tenantContext.TenantId is not { } tenantId)
        {
            return Error.Forbidden(ErrorCodes.Auth.Forbidden, "Member not found.");
        }

        var message = await store.FindMessageByIdAsync(request.ChannelId, request.MessageId, cancellationToken);
        if (message is null || message.IsDeleted)
        {
            return Error.NotFound(ErrorCodes.Messaging.MessageNotFound, "Message not found.");
        }

        if (message.SenderMemberId != actor.Id && !currentUser.HasPermission(Permissions.MessagingManage))
        {
            return Error.Forbidden(ErrorCodes.Messaging.CannotModifyOthersMessage, "You can only delete your own messages.");
        }

        message.SoftDelete(clock.GetUtcNow());
        await store.SaveChangesAsync(cancellationToken);

        await realtimePublisher.PublishMessageAsync(
            new ChatRealtimeEvent(tenantId.Value, message.ChannelId.Value, message.Id.Value, message.SenderMemberId.Value, message.Body, message.SentAt, message.EditedAt, message.IsDeleted),
            cancellationToken);

        return Result.Success();
    }
}

public sealed record MarkChannelReadCommand(ChannelId ChannelId) : ICommand, IRequirePermission
{
    public string Permission => Permissions.MessagingUse;
}

internal sealed class MarkChannelReadCommandHandler(
    IMessagingStore store,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<MarkChannelReadCommand>
{
    public async Task<Result> Handle(MarkChannelReadCommand request, CancellationToken cancellationToken)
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

        var membership = channel.Members.FirstOrDefault(m => m.MemberId == actor.Id);
        if (membership is null)
        {
            if (channel.Kind == ChannelKind.Public)
            {
                membership = channel.AddMember(actor.Id);
                store.AddChannelMember(membership);
            }
            else
            {
                return Error.Forbidden(ErrorCodes.Messaging.NotChannelMember, "You are not a member of this channel.");
            }
        }

        membership.MarkRead(clock.GetUtcNow());
        await store.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
