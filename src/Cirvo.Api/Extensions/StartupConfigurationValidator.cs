namespace Cirvo.Api.Extensions;

/// <summary>
/// Fail fast: the host refuses to start when its connection strings, token settings or CORS origins are missing or unsafe, and
/// reports every problem at once. Messages name the setting, never its value. (The JWT signing key itself is checked in
/// <see cref="AuthenticationExtensions"/>.)
/// </summary>
internal static class StartupConfigurationValidator
{
    private const string CommittedDevPassword = "cirvo_app_dev";

    public static void Validate(IConfiguration configuration, IHostEnvironment environment)
    {
        var problems = Collect(configuration, environment);
        if (problems.Count > 0)
        {
            throw new InvalidOperationException("Invalid configuration, refusing to start:" + Environment.NewLine + " - " + string.Join(Environment.NewLine + " - ", problems));
        }
    }

    internal static List<string> Collect(IConfiguration configuration, IHostEnvironment environment)
    {
        var problems = new List<string>();

        Require(problems, configuration.GetConnectionString("Postgres"), "ConnectionStrings:Postgres");
        Require(problems, configuration.GetConnectionString("Redis"), "ConnectionStrings:Redis");
        Require(problems, configuration["Jwt:Issuer"], "Jwt:Issuer");
        Require(problems, configuration["Jwt:Audience"], "Jwt:Audience");

        if (environment.IsProduction() && configuration.GetConnectionString("Postgres")?.Contains(CommittedDevPassword, StringComparison.Ordinal) == true)
        {
            problems.Add("ConnectionStrings:Postgres still uses the committed development password; supply it from the secret store.");
        }

        if (environment.IsProduction())
        {
            var pepper = configuration["Auth:PasswordPepper"];
            if (string.IsNullOrWhiteSpace(pepper) || pepper.Length < 32)
            {
                problems.Add("Auth:PasswordPepper must be configured (at least 32 characters) in Production.");
            }

            if (configuration.GetValue<bool>("DevTools:Enabled"))
            {
                problems.Add("DevTools:Enabled must be false in Production.");
            }
        }

        var origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
        if (origins.Length == 0)
        {
            problems.Add("Cors:Origins must list at least one allowed origin.");
        }

        foreach (var origin in origins)
        {
            if (origin == "*" || !Uri.TryCreate(origin, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || uri.AbsolutePath != "/")
            {
                problems.Add("Cors:Origins entries must be absolute http(s) origins without a path (credentials are allowed, so no wildcard).");
                break;
            }

            if (environment.IsProduction() && (uri.IsLoopback || uri.Scheme != "https"))
            {
                problems.Add("Cors:Origins in Production must be https and not localhost.");
                break;
            }
        }

        return problems;
    }

    private static void Require(List<string> problems, string? value, string key)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            problems.Add($"{key} is not configured.");
        }
    }
}
