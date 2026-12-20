using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Common.Identifiers;
using FluentAssertions;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.IntegrationTests;

public class RedisPlatformTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly TenantId A = new(ApiFactory.TenantA);
    private static readonly TenantId B = new(ApiFactory.TenantB);

    private T Service<T>() where T : notnull => factory.Services.GetRequiredService<T>();

    [Fact]
    public async Task Presence_is_scoped_per_tenant_and_workspace_and_ignores_stale_entries()
    {
        var presence = Service<IPresenceStore>();
        var workspace = Guid.CreateVersion7();
        var alice = Guid.CreateVersion7();
        var bob = Guid.CreateVersion7();

        await presence.SetAsync(A, workspace, alice, PresenceState.Online);
        await presence.SetAsync(A, workspace, bob, PresenceState.InMeeting);

        var inA = await presence.ListAsync(A, workspace, TimeSpan.FromMinutes(1));
        inA.Select(e => (e.UserId, e.State)).Should().BeEquivalentTo([(alice, PresenceState.Online), (bob, PresenceState.InMeeting)]);
        (await presence.ListAsync(B, workspace, TimeSpan.FromMinutes(1))).Should().BeEmpty("tenant B must never see tenant A's presence");

        await presence.RemoveAsync(A, workspace, bob);
        (await presence.ListAsync(A, workspace, TimeSpan.FromMinutes(1))).Should().ContainSingle().Which.UserId.Should().Be(alice);

        await Task.Delay(1100, TestContext.Current.CancellationToken);
        (await presence.ListAsync(A, workspace, TimeSpan.FromMilliseconds(500))).Should().BeEmpty("entries older than the stale window are ignored");
    }

    [Fact]
    public async Task Streams_deliver_at_least_once_until_acknowledged()
    {
        var stream = Service<ISignalStream>();
        const string name = "attendance";
        const string group = "fold";
        await stream.EnsureGroupAsync(A, name, group);
        await stream.EnsureGroupAsync(A, name, group); // idempotent

        await stream.PublishAsync(A, name, new Dictionary<string, string> { ["event"] = "heartbeat", ["user"] = "u1" });
        await stream.PublishAsync(A, name, new Dictionary<string, string> { ["event"] = "heartbeat", ["user"] = "u2" });

        var first = await stream.ReadAsync(A, name, group, "worker-1", count: 10);
        first.Should().HaveCount(2);
        first[0].Fields["user"].Should().Be("u1");

        // Not acknowledged: the same consumer gets them again (crash recovery).
        var again = await stream.ReadAsync(A, name, group, "worker-1", count: 10);
        again.Select(m => m.Id).Should().Equal(first.Select(m => m.Id));

        await stream.AcknowledgeAsync(A, name, group, first.Select(m => m.Id));
        (await stream.ReadAsync(A, name, group, "worker-1", count: 10)).Should().BeEmpty();

        await stream.EnsureGroupAsync(B, name, group);
        (await stream.ReadAsync(B, name, group, "worker-1", count: 10)).Should().BeEmpty("streams are per tenant");
    }

    [Fact]
    public async Task Rate_limiter_allows_the_limit_then_blocks_until_the_window_slides()
    {
        var limiter = Service<IRateLimiter>();
        var key = $"test:{Guid.CreateVersion7():N}";
        var window = TimeSpan.FromSeconds(2);

        for (var i = 0; i < 3; i++)
        {
            (await limiter.TryAcquireAsync(key, limit: 3, window)).Allowed.Should().BeTrue();
        }

        var blocked = await limiter.TryAcquireAsync(key, limit: 3, window);
        blocked.Allowed.Should().BeFalse();
        blocked.RetryAfter.Should().BeGreaterThan(TimeSpan.Zero).And.BeLessThanOrEqualTo(window);

        await Task.Delay(window + TimeSpan.FromMilliseconds(300), TestContext.Current.CancellationToken);
        (await limiter.TryAcquireAsync(key, limit: 3, window)).Allowed.Should().BeTrue();
    }

    [Fact]
    public async Task Rate_limiter_never_overshoots_under_concurrency()
    {
        var limiter = Service<IRateLimiter>();
        var key = $"test:{Guid.CreateVersion7():N}";

        var results = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => limiter.TryAcquireAsync(key, limit: 10, TimeSpan.FromMinutes(1))));

        results.Count(r => r.Allowed).Should().Be(10);
    }

    [Fact]
    public async Task Hybrid_cache_uses_redis_as_its_second_level()
    {
        var cache = Service<HybridCache>();
        var key = $"t:{ApiFactory.TenantA}:test:{Guid.CreateVersion7():N}";
        var calls = 0;

        for (var i = 0; i < 3; i++)
        {
            var value = await cache.GetOrCreateAsync(key, _ => { calls++; return ValueTask.FromResult("computed"); }, cancellationToken: TestContext.Current.CancellationToken);
            value.Should().Be("computed");
        }

        calls.Should().Be(1);
    }
}
