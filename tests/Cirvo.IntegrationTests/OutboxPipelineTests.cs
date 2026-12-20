using System.Net;
using Cirvo.Application.Features.Pings;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace Cirvo.IntegrationTests;

/// <summary>
/// Phase 1 exit criterion: Controller → pipeline → handler → repository → outbox → event handler, on the real host and database.
/// </summary>
public class OutboxPipelineTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static async Task Eventually(Func<Task<bool>> condition, int seconds = 30)
    {
        var deadline = DateTime.UtcNow.AddSeconds(seconds);
        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
            {
                return;
            }

            await Task.Delay(200, TestContext.Current.CancellationToken);
        }

        throw new TimeoutException("Condition was not met in time.");
    }

    private Task<long> AuditRows(Guid tenant, string action) =>
        DatabaseSetup.ScalarAsync(factory.AppConnectionString, tenant, $"SELECT count(*) FROM app.audit_logs WHERE action = '{action}'");

    [Fact]
    public async Task A_command_flows_through_the_outbox_to_the_consumer_in_the_right_tenant()
    {
        var client = factory.CreateClientFor(ApiFactory.TenantA);

        var response = await client.PostAsJsonAsync("/api/v1/pings", new { message = "hello" }, TestContext.Current.CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        await Eventually(async () => await AuditRows(ApiFactory.TenantA, "ping.recorded") == 1);

        (await AuditRows(ApiFactory.TenantB, "ping.recorded")).Should().Be(0, "the consumer ran in tenant A, not B");
        (await DatabaseSetup.ScalarAsync(factory.AppConnectionString, ApiFactory.TenantA, "SELECT count(*) FROM app.ping_records")).Should().Be(1);
    }

    [Fact]
    public async Task A_failed_command_publishes_nothing()
    {
        var client = factory.CreateClientFor(ApiFactory.TenantB);

        var response = await client.PostAsJsonAsync("/api/v1/pings", new { message = "" }, TestContext.Current.CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await Task.Delay(1500, TestContext.Current.CancellationToken);
        (await AuditRows(ApiFactory.TenantB, "ping.recorded")).Should().Be(0);
        (await DatabaseSetup.ScalarAsync(factory.AppConnectionString, ApiFactory.TenantB, "SELECT count(*) FROM app.ping_records")).Should().Be(0);
    }

    [Fact]
    public async Task A_message_without_a_tenant_header_is_dead_lettered_and_never_processed()
    {
        // Resolving the bus first starts the host, which is what creates the Wolverine tables.
        var bus = factory.Services.GetRequiredService<IMessageBus>();
        var before = await DatabaseSetup.ScalarAsync(factory.OwnerConnectionString, null, "SELECT count(*) FROM messaging.wolverine_dead_letters");

        await bus.PublishAsync(new PingRecordedIntegrationEvent(Guid.CreateVersion7(), ApiFactory.TenantA, "no-tenant-header"));

        await Eventually(async () => await DatabaseSetup.ScalarAsync(factory.OwnerConnectionString, null, "SELECT count(*) FROM messaging.wolverine_dead_letters") > before);
        (await AuditRows(ApiFactory.TenantA, "ping.recorded")).Should().BeLessThanOrEqualTo(1, "the headerless message must not have produced an audit row");
    }
}
