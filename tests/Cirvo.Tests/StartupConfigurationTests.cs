using Cirvo.Api.Extensions;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NSubstitute;

namespace Cirvo.Tests;

public class StartupConfigurationTests
{
    private static Dictionary<string, string?> Valid() => new()
    {
        ["ConnectionStrings:Postgres"] = "Host=db;Database=cirvo;Username=cirvo_app;Password=s3cret",
        ["ConnectionStrings:Redis"] = "redis:6379",
        ["Jwt:Issuer"] = "cirvo",
        ["Jwt:Audience"] = "cirvo-api",
        ["Auth:PasswordPepper"] = "production-pepper-from-secret-store-0123456789",
        ["Cors:Origins:0"] = "https://app.example.com",
    };

    private static List<string> Problems(Dictionary<string, string?> settings, string environment = "Production")
    {
        var host = Substitute.For<IHostEnvironment>();
        host.EnvironmentName.Returns(environment);
        return StartupConfigurationValidator.Collect(new ConfigurationBuilder().AddInMemoryCollection(settings).Build(), host);
    }

    [Fact]
    public void A_complete_configuration_is_accepted() => Problems(Valid()).Should().BeEmpty();

    [Theory]
    [InlineData("ConnectionStrings:Postgres")]
    [InlineData("ConnectionStrings:Redis")]
    [InlineData("Jwt:Issuer")]
    [InlineData("Jwt:Audience")]
    public void A_missing_required_setting_is_reported_by_name(string key)
    {
        var settings = Valid();
        settings.Remove(key);

        Problems(settings).Should().ContainSingle().Which.Should().Contain(key);
    }

    [Fact]
    public void Missing_cors_origins_and_wildcards_are_rejected()
    {
        var none = Valid();
        none.Remove("Cors:Origins:0");
        Problems(none).Should().ContainSingle().Which.Should().Contain("Cors:Origins");

        var wildcard = Valid();
        wildcard["Cors:Origins:0"] = "*";
        Problems(wildcard).Should().ContainSingle().Which.Should().Contain("wildcard");
    }

    [Fact]
    public void Production_rejects_the_committed_dev_password_and_localhost_origins()
    {
        var settings = Valid();
        settings["ConnectionStrings:Postgres"] = "Host=db;Username=cirvo_app;Password=cirvo_app_dev";
        settings["Cors:Origins:0"] = "http://localhost:3000";

        Problems(settings).Should().HaveCount(2);
        Problems(settings, "Development").Should().BeEmpty("a developer machine may use the dev defaults");
    }

    [Fact]
    public void Problems_never_echo_secret_values()
    {
        var settings = Valid();
        settings["ConnectionStrings:Postgres"] = "Host=db;Username=cirvo_app;Password=cirvo_app_dev";

        string.Join(' ', Problems(settings)).Should().NotContain("Password=");
    }

    [Fact]
    public void Production_rejects_missing_password_pepper_and_enabled_devtools()
    {
        var settings = Valid();
        settings["Auth:PasswordPepper"] = "short";
        settings["DevTools:Enabled"] = "true";

        var problems = Problems(settings);
        problems.Should().HaveCount(2);
        problems.Should().Contain(p => p.Contains("Auth:PasswordPepper", StringComparison.Ordinal));
        problems.Should().Contain(p => p.Contains("DevTools:Enabled", StringComparison.Ordinal));

        Problems(settings, "Development").Should().BeEmpty();
    }
}
