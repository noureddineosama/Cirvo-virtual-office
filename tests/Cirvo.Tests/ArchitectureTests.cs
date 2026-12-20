using FluentAssertions;
using NetArchTest.Rules;

namespace Cirvo.Tests;

public class ArchitectureTests
{
    private static readonly System.Reflection.Assembly Domain = typeof(Cirvo.Domain.Common.Guard).Assembly;
    private static readonly System.Reflection.Assembly Application = typeof(Cirvo.Application.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly Infrastructure = typeof(Cirvo.Infrastructure.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly Api = typeof(Cirvo.Api.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly WorldServer = typeof(Cirvo.WorldServer.Hubs.WorldHub).Assembly;

    [Fact]
    public void Domain_depends_on_nothing_else_in_the_solution() =>
        Types.InAssembly(Domain).ShouldNot().HaveDependencyOnAny("Cirvo.Application", "Cirvo.Infrastructure", "Cirvo.Api", "Microsoft.EntityFrameworkCore")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Application_does_not_depend_on_infrastructure_or_api() =>
        Types.InAssembly(Application).ShouldNot().HaveDependencyOnAny("Cirvo.Infrastructure", "Cirvo.Api", "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Infrastructure_does_not_depend_on_api() =>
        Types.InAssembly(Infrastructure).ShouldNot().HaveDependencyOn("Cirvo.Api")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Controllers_do_not_use_EF_or_repositories() =>
        Types.InAssembly(Api).That().HaveNameEndingWith("Controller")
            .ShouldNot().HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Cirvo.Infrastructure",
                "Cirvo.Application.Common.Interfaces.IRepository", "Cirvo.Application.Common.Interfaces.IReadRepository", "Cirvo.Application.Common.Interfaces.IUnitOfWork")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Pipeline_behaviors_do_not_depend_on_features() =>
        Types.InAssembly(Application).That().ResideInNamespace("Cirvo.Application.Behaviors")
            .ShouldNot().HaveDependencyOn("Cirvo.Application.Features")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Features_do_not_depend_on_other_features()
    {
        var featureNamespaces = Types.InAssembly(Application).That().ResideInNamespaceStartingWith("Cirvo.Application.Features.")
            .GetTypes().Select(t => t.Namespace!).Distinct().ToList();

        foreach (var module in featureNamespaces)
        {
            var others = featureNamespaces.Where(n => n != module).ToArray();
            if (others.Length == 0)
            {
                continue;
            }

            Types.InAssembly(Application).That().ResideInNamespace(module)
                .ShouldNot().HaveDependencyOnAny(others)
                .GetResult().IsSuccessful.Should().BeTrue($"feature module {module} must not depend on another feature module");
        }
    }

    [Fact]
    public void Handlers_do_not_use_HttpContext() =>
        Types.InAssembly(Application).That().HaveNameEndingWith("Handler")
            .ShouldNot().HaveDependencyOn("Microsoft.AspNetCore.Http")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Domain_has_no_framework_or_library_dependencies() =>
        Types.InAssembly(Domain).ShouldNot().HaveDependencyOnAny(
                "Microsoft.Extensions", "Microsoft.AspNetCore", "System.Text.Json", "NodaTime", "Hangfire", "Wolverine", "StackExchange.Redis", "Npgsql")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Application_depends_on_abstractions_not_infrastructure_libraries() =>
        Types.InAssembly(Application).ShouldNot().HaveDependencyOnAny(
                "Microsoft.Extensions.Caching", "StackExchange.Redis", "Hangfire", "Wolverine", "Npgsql", "NodaTime", "Microsoft.FeatureManagement")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Only_the_composition_root_references_infrastructure_from_the_api()
    {
        var result = Types.InAssembly(Api).That().DoNotHaveName("Program").And().DoNotResideInNamespace("Cirvo.Api.Extensions")
            .ShouldNot().HaveDependencyOn("Cirvo.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue($"offenders: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void WorldServer_hubs_and_services_do_not_depend_on_api_or_ef()
    {
        var result = Types.InAssembly(WorldServer)
            .That().ResideInNamespace("Cirvo.WorldServer.Hubs")
            .Or().ResideInNamespace("Cirvo.WorldServer.Services")
            .ShouldNot().HaveDependencyOnAny("Cirvo.Api", "Cirvo.Infrastructure", "Microsoft.EntityFrameworkCore")
            .GetResult();

        result.IsSuccessful.Should().BeTrue($"offenders: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
