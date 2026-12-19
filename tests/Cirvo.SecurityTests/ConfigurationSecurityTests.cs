using System.Reflection;
using System.Text.Json;
using Cirvo.Domain.Abstractions;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace Cirvo.SecurityTests;

public class ConfigurationSecurityTests
{
    [Fact]
    public void Committed_appsettings_contain_no_signing_key()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        doc.RootElement.GetProperty("Jwt").GetProperty("SigningKey").GetString().Should().BeNullOrEmpty(
            "secrets come from the environment / secret store, never from the repository");
    }

    [Fact]
    public void Controller_actions_never_bind_domain_entities_or_tenant_scoped_types()
    {
        var offenders = typeof(Program).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract)
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .SelectMany(m => m.GetParameters().Select(p => (Method: $"{m.DeclaringType!.Name}.{m.Name}", p.ParameterType)))
            .Where(x => typeof(ITenantScoped).IsAssignableFrom(x.ParameterType) || typeof(IAuditable).IsAssignableFrom(x.ParameterType))
            .Select(x => x.Method)
            .ToList();

        offenders.Should().BeEmpty("DTOs only — entity binding enables mass assignment of TenantId/Status/CreatedBy");
    }
}
