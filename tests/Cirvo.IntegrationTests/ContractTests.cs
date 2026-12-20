using System.Text.Json.Nodes;
using FluentAssertions;

namespace Cirvo.IntegrationTests;

/// <summary>Verifies the OpenAPI 3.0 contract served directly by <c>Cirvo.Api</c>.</summary>
public class ContractTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task The_openapi_document_is_valid_v3_and_describes_expected_v1_routes()
    {
        var json = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);
        var document = JsonNode.Parse(json)!.AsObject();

        document["openapi"]!.GetValue<string>().Should().StartWith("3.0.");
        var paths = document["paths"]!.AsObject().Select(p => p.Key).ToList();

        paths.Should().NotBeEmpty()
            .And.OnlyContain(p => p.StartsWith("/api/v1/"), "breaking changes go to /api/v2, never into v1")
            .And.Contain(["/api/v1/ping", "/api/v1/pings", "/api/v1/pings/{id}"]);
    }
}
