using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Features.Messaging;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Messaging.Entities;
using Cirvo.Domain.Results;
using Cirvo.Domain.Tenancy.Entities;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;

namespace Cirvo.Tests;

public class ChatMessagingTests
{
    [Fact]
    public async Task Send_message_persists_and_publishes_realtime_event_for_channel_members()
    {
        var ct = TestContext.Current.CancellationToken;
        var now = new DateTimeOffset(2026, 12, 20, 20, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);
        var tenantId = TenantId.New();
        var userId = UserId.New();
        var member = OrganizationMember.Add(userId, RoleId.New(), MembershipStatus.Active, null);
        var channel = Channel.Create(ChannelKind.Team, "Engineering", TeamId.New());
        channel.AddMember(member.Id);

        var store = Substitute.For<IMessagingStore>();
        store.GetMemberByUserIdAsync(userId, ct).Returns(member);
        store.FindChannelByIdAsync(channel.Id, ct).Returns(channel);

        var publisher = Substitute.For<IChatRealtimePublisher>();
        var tenantContext = Substitute.For<ITenantContext>();
        tenantContext.TenantId.Returns(tenantId);
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns(userId);

        var handler = new SendMessageCommandHandler(store, publisher, tenantContext, currentUser, clock);
        var result = await handler.Handle(new SendMessageCommand(channel.Id, "Hello team!"), ct);

        result.IsSuccess.Should().BeTrue();
        result.Value.Body.Should().Be("Hello team!");
        await publisher.Received(1).PublishMessageAsync(
            Arg.Is<ChatRealtimeEvent>(e => e.TenantId == tenantId.Value && e.ChannelId == channel.Id.Value && e.Body == "Hello team!"),
            ct);
    }

    [Fact]
    public async Task Non_member_cannot_send_message_to_private_or_team_channel()
    {
        var ct = TestContext.Current.CancellationToken;
        var userId = UserId.New();
        var member = OrganizationMember.Add(userId, RoleId.New(), MembershipStatus.Active, null);
        var channel = Channel.Create(ChannelKind.Direct, null, null);

        var store = Substitute.For<IMessagingStore>();
        store.GetMemberByUserIdAsync(userId, ct).Returns(member);
        store.FindChannelByIdAsync(channel.Id, ct).Returns(channel);

        var tenantContext = Substitute.For<ITenantContext>();
        tenantContext.TenantId.Returns(TenantId.New());
        var currentUser = Substitute.For<ICurrentUser>();
        currentUser.UserId.Returns(userId);

        var handler = new SendMessageCommandHandler(store, Substitute.For<IChatRealtimePublisher>(), tenantContext, currentUser, new FakeTimeProvider());
        var result = await handler.Handle(new SendMessageCommand(channel.Id, "Sneak in"), ct);

        result.IsFailure.Should().BeTrue();
        result.Error.Code.Should().Be(ErrorCodes.Messaging.NotChannelMember);
    }
}
