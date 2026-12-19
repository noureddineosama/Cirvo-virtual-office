using FluentAssertions;
using NetArchTest.Rules;

namespace Cirvo.Tests;

public class ArchitectureTests
{
    private static readonly System.Reflection.Assembly Domain = typeof(Cirvo.Domain.Primitives.Guard).Assembly;
    private static readonly System.Reflection.Assembly Application = typeof(Cirvo.Application.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly Infrastructure = typeof(Cirvo.Infrastructure.DependencyInjection).Assembly;
    private static readonly System.Reflection.Assembly Api = typeof(Program).Assembly;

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
            .ShouldNot().HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Cirvo.Infrastructure", "Cirvo.Application.Persistence")
            .GetResult().IsSuccessful.Should().BeTrue();

    [Fact]
    public void Handlers_do_not_use_HttpContext() =>
        Types.InAssembly(Application).That().HaveNameEndingWith("Handler")
            .ShouldNot().HaveDependencyOn("Microsoft.AspNetCore.Http")
            .GetResult().IsSuccessful.Should().BeTrue();
}
