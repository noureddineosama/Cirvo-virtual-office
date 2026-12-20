using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Enums;
using Cirvo.Domain.Workspaces.Entities;
using Cirvo.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.TenantIsolationTests;

/// <summary>Navigation properties work end to end against the real schema, as the low-privilege role, under row-level security.</summary>
public class NavigationTests(PostgresFixture db) : IClassFixture<PostgresFixture>
{
    private AppDbContext CreateContext(Guid tenant)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(db.AppConnectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations", "app"))
            .UseSnakeCaseNamingConvention()
            .Options;
        return new AppDbContext(options, new FixedTenant(tenant));
    }

    [Fact]
    public async Task Parent_to_child_and_child_to_parent_navigations_load_inside_one_tenant()
    {
        var ct = TestContext.Current.CancellationToken;
        var tenant = PostgresFixture.TenantA;
        var workspace = Workspace.Create("HQ", $"hq-{Guid.CreateVersion7():N}", isDefault: false);
        workspace.TenantId = tenant;
        workspace.CreatedAt = DateTimeOffset.UtcNow;
        var room = Room.Create(workspace.Id, "Studio A", RoomType.Meeting, capacity: 12);
        room.TenantId = tenant;
        room.CreatedAt = DateTimeOffset.UtcNow;

        await using (var write = CreateContext(tenant))
        {
            await using var tx = await write.Database.BeginTransactionAsync(ct);
            await write.Database.ExecuteSqlAsync($"SELECT set_config('app.tenant_id', {tenant.ToString()}, true)", ct);
            write.AddRange(workspace, room);
            await write.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        await using var read = CreateContext(tenant);
        await using var readTx = await read.Database.BeginTransactionAsync(ct);
        await read.Database.ExecuteSqlAsync($"SELECT set_config('app.tenant_id', {tenant.ToString()}, true)", ct);

        var loaded = await read.Set<Workspace>().Include(w => w.Rooms).SingleAsync(w => w.Id == workspace.Id, ct);
        loaded.Rooms.Should().ContainSingle().Which.Name.Should().Be("Studio A");

        var back = await read.Set<Room>().Include(r => r.Workspace).SingleAsync(r => r.Id == room.Id, ct);
        back.Workspace!.Name.Should().Be("HQ");
    }

    [Fact]
    public async Task Navigations_never_cross_tenants()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var other = CreateContext(PostgresFixture.TenantB);
        await using var tx = await other.Database.BeginTransactionAsync(ct);
        await other.Database.ExecuteSqlAsync($"SELECT set_config('app.tenant_id', {PostgresFixture.TenantB.ToString()}, true)", ct);

        (await other.Set<Workspace>().Include(w => w.Rooms).ToListAsync(ct)).Should().BeEmpty("tenant B owns no workspaces");
    }

    private sealed class FixedTenant(Guid tenant) : ITenantContext
    {
        public bool IsResolved => true;

        public TenantId? TenantId => new TenantId(tenant);

        public TenantId RequireTenantId() => new(tenant);
    }
}
