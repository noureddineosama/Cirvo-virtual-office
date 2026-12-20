using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Cirvo.IntegrationTests;

/// <summary>
/// The authorization-matrix harness. Every controller endpoint must have exactly one row in <see cref="Rows"/> saying who may call it;
/// the build fails for an endpoint without a row (no policy), a row without an endpoint (stale), or a row that disagrees with the
/// endpoint's real metadata. Later phases only add rows (permission and role columns arrive with RBAC in Phase 3).
/// </summary>
public class AuthorizationMatrixTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public enum Access
    {
        /// <summary>No token needed.</summary>
        Anonymous,

        /// <summary>Any valid token; tenant-scoped rules are enforced in the handler.</summary>
        Authenticated,
    }

    /// <summary>The matrix: <c>METHOD route</c> with <c>{version}</c> replaced by <c>1</c>.</summary>
    private static readonly Dictionary<string, Access> Rows = new()
    {
        ["GET /api/v1/ping"] = Access.Anonymous,
        ["POST /api/v1/pings"] = Access.Authenticated,
        ["GET /api/v1/pings/{id:guid}"] = Access.Authenticated,
    };

    private IEnumerable<(string Key, bool AllowsAnonymous, bool HasAuthorize)> Endpoints() =>
        factory.Services.GetServices<EndpointDataSource>().SelectMany(s => s.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .SelectMany(e =>
            {
                var methods = e.Metadata.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? [];
                var route = "/" + e.RoutePattern.RawText!.TrimStart('/').Replace("{version:apiVersion}", "1", StringComparison.Ordinal);
                return methods.Select(m => (
                    Key: $"{m} {route}",
                    AllowsAnonymous: e.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                    HasAuthorize: e.Metadata.GetOrderedMetadata<IAuthorizeData>().Any()));
            })
            .Distinct();

    [Fact]
    public void Every_endpoint_has_a_row_in_the_matrix_and_every_row_has_an_endpoint()
    {
        var actual = Endpoints().Select(e => e.Key).ToHashSet();

        actual.Except(Rows.Keys).Should().BeEmpty("a new endpoint needs a matrix row stating who may call it");
        Rows.Keys.Except(actual).Should().BeEmpty("stale matrix rows must be removed");
    }

    [Fact]
    public void Declared_access_matches_the_endpoint_metadata()
    {
        foreach (var endpoint in Endpoints())
        {
            var declared = Rows[endpoint.Key];
            if (declared == Access.Anonymous)
            {
                endpoint.AllowsAnonymous.Should().BeTrue($"{endpoint.Key} is declared anonymous");
            }
            else
            {
                endpoint.AllowsAnonymous.Should().BeFalse($"{endpoint.Key} is declared protected");
                endpoint.HasAuthorize.Should().BeTrue($"{endpoint.Key} needs [Authorize] (or a policy)");
            }
        }
    }

    [Fact]
    public async Task Protected_endpoints_answer_401_without_a_token_and_anonymous_ones_do_not()
    {
        var client = factory.CreateClient();
        foreach (var (key, access) in Rows)
        {
            var parts = key.Split(' ', 2);
            var url = parts[1].Replace("{id:guid}", Guid.CreateVersion7().ToString(), StringComparison.Ordinal);
            using var request = new HttpRequestMessage(new HttpMethod(parts[0]), url);
            if (parts[0] == "POST")
            {
                request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            }

            var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            if (access == Access.Authenticated)
            {
                response.StatusCode.Should().Be(HttpStatusCode.Unauthorized, key);
            }
            else
            {
                response.StatusCode.Should().NotBe(HttpStatusCode.Unauthorized, key);
                if (!parts[1].Contains('{', StringComparison.Ordinal))
                {
                    response.StatusCode.Should().NotBe(HttpStatusCode.NotFound, $"{key} must be routable");
                }
            }
        }
    }
}
