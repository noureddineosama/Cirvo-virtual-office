namespace Cirvo.Infrastructure.Persistence.Factories;

/// <summary>
/// Used only by <c>dotnet ef</c>. Migrations always run as the schema-owner role (<c>cirvo_owner</c>), never as the
/// low-privilege application role. Override with the <c>CIRVO_MIGRATIONS_CONNECTION</c> environment variable.
/// </summary>
internal static class DesignTimeConnection
{
    public static string Value =>
        Environment.GetEnvironmentVariable("CIRVO_MIGRATIONS_CONNECTION")
        ?? "Host=localhost;Port=5433;Database=cirvo;Username=cirvo_owner;Password=cirvo_owner_dev";
}
