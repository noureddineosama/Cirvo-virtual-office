using System.Net;
using FluentAssertions;

namespace Cirvo.IntegrationTests;

public class HealthAndSecurityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Liveness_and_readiness_are_healthy_when_postgres_and_redis_are_up()
    {
        var client = factory.CreateClient();

        (await client.GetAsync("/health/live", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/health/ready", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Protected_endpoints_reject_anonymous_and_tampered_tokens()
    {
        var anonymous = factory.CreateClient();
        (await anonymous.GetAsync($"/api/v1/pings/{Guid.CreateVersion7()}", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var tampered = factory.CreateClient();
        tampered.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ApiFactory.CreateToken(ApiFactory.TenantA, Guid.CreateVersion7()) + "x");
        (await tampered.GetAsync($"/api/v1/pings/{Guid.CreateVersion7()}", TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_responses_carry_a_stable_code_and_a_localized_message()
    {
        var client = factory.CreateClientFor(ApiFactory.TenantA);
        var id = Guid.CreateVersion7();

        var english = await client.GetAsync($"/api/v1/pings/{id}", TestContext.Current.CancellationToken);
        english.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var englishBody = await english.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        englishBody.Should().Contain("\"code\":\"ping.not_found\"").And.Contain("Ping not found.").And.Contain("traceId");

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/pings/{id}");
        request.Headers.AcceptLanguage.ParseAdd("ar");
        var arabic = await client.SendAsync(request, TestContext.Current.CancellationToken);
        var arabicBody = await arabic.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        arabicBody.Should().Contain("\"code\":\"ping.not_found\"", "the code is the same in every language");
        arabicBody.Should().NotContain("Ping not found.");
    }

    [Fact]
    public async Task Security_headers_are_present()
    {
        var response = await factory.CreateClient().GetAsync("/health/live", TestContext.Current.CancellationToken);

        response.Headers.GetValues("X-Content-Type-Options").Should().Contain("nosniff");
        response.Headers.Contains("X-Correlation-Id").Should().BeTrue();
    }
}
