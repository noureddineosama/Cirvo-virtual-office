using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Models;
using Cirvo.Domain.Realtime;
using Cirvo.Infrastructure.Realtime;
using Cirvo.WorldServer.Contracts;
using Cirvo.WorldServer.Hubs;
using Cirvo.WorldServer.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace Cirvo.Tests;

public class Phase8WorldServerAndMediaTests
{
    private static RealtimeTicketPayload MakeTicket(
        Guid tenantId,
        Guid workspaceId,
        Guid participantId,
        IReadOnlyList<Guid>? allowedRestrictedRooms = null,
        bool isGuest = false) => new(
            tenantId,
            workspaceId,
            participantId,
            "Alice",
            isGuest ? "Guest" : "Student",
            isGuest,
            ["realtime.connect"],
            allowedRestrictedRooms ?? [],
            AllowMicrophone: !isGuest,
            AllowCamera: !isGuest,
            AllowScreenShare: !isGuest,
            ExpiresAt: DateTimeOffset.UtcNow.AddMinutes(5));

    [Fact]
    public void Authoritative_movement_rejects_out_of_bounds_speed_hacks_collisions_and_restricted_rooms()
    {
        var restrictedRoomId = Guid.CreateVersion7();
        var map = new GridMapSpec(
            width: 20,
            height: 20,
            blockedTiles: new HashSet<GridPosition> { new(2, 0), new(5, 5) },
            rooms: [new RoomBounds(restrictedRoomId, 10, 10, 15, 15, IsRestricted: true)],
            maxTilesPerSecond: 6.0);

        var current = new GridPosition(0, 0);
        var noRooms = new HashSet<Guid>();

        // Out of bounds
        MovementValidator.Validate(map, current, new MoveIntent(-1, 0), TimeSpan.FromSeconds(1), noRooms)
            .Should().Match<MoveValidationResult>(r => !r.IsAccepted && r.RejectionReason == "out_of_bounds");

        // Speed hack (teleport across map in 100ms)
        MovementValidator.Validate(map, current, new MoveIntent(18, 18), TimeSpan.FromMilliseconds(100), noRooms)
            .Should().Match<MoveValidationResult>(r => !r.IsAccepted && r.RejectionReason == "speed_exceeded");

        // Wall collision on target
        MovementValidator.Validate(map, new GridPosition(1, 0), new MoveIntent(2, 0), TimeSpan.FromSeconds(1), noRooms)
            .Should().Match<MoveValidationResult>(r => !r.IsAccepted && r.RejectionReason == "collision");

        // Wall tunneling (moving from (1,0) to (3,0) passes through blocked (2,0))
        MovementValidator.Validate(map, new GridPosition(1, 0), new MoveIntent(3, 0), TimeSpan.FromSeconds(1), noRooms)
            .Should().Match<MoveValidationResult>(r => !r.IsAccepted && r.RejectionReason == "collision");

        // Restricted room denied
        MovementValidator.Validate(map, new GridPosition(9, 10), new MoveIntent(10, 10), TimeSpan.FromSeconds(1), noRooms)
            .Should().Match<MoveValidationResult>(r => !r.IsAccepted && r.RejectionReason == "room_access_denied" && r.DeniedRoomId == restrictedRoomId);

        // Restricted room allowed when in allowed set
        var allowedRooms = new HashSet<Guid> { restrictedRoomId };
        MovementValidator.Validate(map, new GridPosition(9, 10), new MoveIntent(10, 10), TimeSpan.FromSeconds(1), allowedRooms)
            .Should().Match<MoveValidationResult>(r => r.IsAccepted && r.RoomId == restrictedRoomId);
    }

    [Fact]
    public void Shard_enforces_tenant_group_isolation_flood_throttling_and_resume_token_reconnect()
    {
        var now = new DateTimeOffset(2026, 12, 20, 18, 0, 0, TimeSpan.Zero);
        var clock = new FakeTimeProvider(now);
        var manager = new WorkspaceShardManager(clock);

        var tenantA = Guid.CreateVersion7();
        var tenantB = Guid.CreateVersion7();
        var workspaceId = Guid.CreateVersion7();

        // Cross-tenant group names are strictly distinct even for the same workspace id.
        WorkspaceShardManager.GroupName(tenantA, workspaceId)
            .Should().NotBe(WorkspaceShardManager.GroupName(tenantB, workspaceId));

        var userId = Guid.CreateVersion7();
        var session1 = manager.RegisterConnection("conn-1", MakeTicket(tenantA, workspaceId, userId));
        var snap1 = manager.Join(session1, resumeToken: null, out var resumed1);
        resumed1.Should().BeFalse();
        snap1.ResumeToken.Should().NotBeNullOrWhiteSpace();

        // Move to (1, 0)
        clock.Advance(TimeSpan.FromMilliseconds(250));
        var moveOk = manager.ApplyMove(session1, new MoveIntentDto(1, 0, "right"));
        moveOk.IsAccepted.Should().BeTrue();

        // Disconnect and reconnect with resume token -> position restored!
        manager.Disconnect("conn-1");
        var session2 = manager.RegisterConnection("conn-2", MakeTicket(tenantA, workspaceId, userId));
        var snap2 = manager.Join(session2, snap1.ResumeToken, out var resumed2);
        resumed2.Should().BeTrue();
        snap2.Participants.Should().ContainSingle(p => p.ParticipantId == userId && p.X == 1 && p.Y == 0 && p.Facing == "right");

        // Flood throttling: > 15 moves within 1 second is throttled.
        var throttled = false;
        for (var i = 0; i < 20; i++)
        {
            var res = manager.ApplyMove(session2, new MoveIntentDto(1, 0));
            if (res.IsThrottled)
            {
                throttled = true;
                break;
            }
        }

        throttled.Should().BeTrue("abusive move floods must be throttled per connection");
    }

    [Fact]
    public async Task LiveKit_media_provider_mints_scoped_tokens_and_verifies_webhook_signatures()
    {
        var ct = TestContext.Current.CancellationToken;
        var opts = Options.Create(new LiveKitOptions
        {
            ServerUrl = "wss://livekit.cirvo.test",
            ApiKey = "cirvo-key",
            ApiSecret = "super-secret-livekit-signing-key-32-bytes-long",
        });
        var provider = new LiveKitMediaProvider(opts, TimeProvider.System, NullLogger<LiveKitMediaProvider>.Instance);

        var token = await provider.IssueScopedTokenAsync(
            new MediaTokenRequest("t-1-r-1", "user-1", "Alice", true, false, false, true, true, TimeSpan.FromMinutes(10)),
            ct);

        token.Token.Split('.').Should().HaveCount(3);
        token.ServerUrl.Should().Be("wss://livekit.cirvo.test");

        const string body = "{\"id\":\"ev_1\",\"event\":\"egress_ended\"}";
        var hmac = Convert.ToHexStringLower(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(opts.Value.ApiSecret),
            Encoding.UTF8.GetBytes(body)));

        provider.VerifyWebhookSignature(body, hmac).Should().BeTrue();
        provider.VerifyWebhookSignature(body + "tampered", hmac).Should().BeFalse();
        provider.VerifyWebhookSignature(body, "invalid-sig").Should().BeFalse();
    }

    [Fact]
    public void WorldHub_and_IWorldHubClient_match_the_AsyncAPI_contract_exactly()
    {
        var repoRoot = FindRepoRoot();
        var yamlPath = Path.Combine(repoRoot, "Docs", "contracts", "world-server.asyncapi.yaml");
        File.Exists(yamlPath).Should().BeTrue($"AsyncAPI contract must exist at {yamlPath}");

        var yaml = File.ReadAllText(yamlPath);

        var hubMethods = typeof(WorldHub)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.Name is not ("OnConnectedAsync" or "OnDisconnectedAsync"))
            .Select(m => m.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        var clientMethods = typeof(IWorldHubClient)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

        foreach (var method in hubMethods)
        {
            yaml.Should().Contain($"      {method}:", $"client-to-hub method {method} must be documented in AsyncAPI");
        }

        foreach (var method in clientMethods)
        {
            yaml.Should().Contain($"      {method}:", $"hub-to-client event {method} must be documented in AsyncAPI");
        }
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Cirvo.slnx")))
        {
            dir = dir.Parent;
        }

        return dir?.FullName ?? throw new InvalidOperationException("Could not locate Cirvo.slnx.");
    }
}
