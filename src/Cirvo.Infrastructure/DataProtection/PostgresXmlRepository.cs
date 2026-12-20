using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Npgsql;

namespace Cirvo.Infrastructure.DataProtection;

/// <summary>
/// Stores the ASP.NET Data Protection key ring in PostgreSQL so every API instance shares the same keys (encrypted tokens and
/// protected payloads stay readable after a restart or on another pod). The table lives in the <c>dataprotection</c> schema owned
/// by the application role and is created on first use.
/// </summary>
internal sealed class PostgresXmlRepository(string connectionString) : IXmlRepository
{
    private const string CreateTable =
        "CREATE TABLE IF NOT EXISTS dataprotection.keys (name text PRIMARY KEY, xml text NOT NULL, created_at timestamptz NOT NULL DEFAULT now());";

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        using (var create = new NpgsqlCommand(CreateTable, connection))
        {
            create.ExecuteNonQuery();
        }

        using var command = new NpgsqlCommand("SELECT xml FROM dataprotection.keys ORDER BY created_at", connection);
        using var reader = command.ExecuteReader();
        var elements = new List<XElement>();
        while (reader.Read())
        {
            elements.Add(XElement.Parse(reader.GetString(0)));
        }

        return elements;
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        using (var create = new NpgsqlCommand(CreateTable, connection))
        {
            create.ExecuteNonQuery();
        }

        using var command = new NpgsqlCommand("INSERT INTO dataprotection.keys (name, xml) VALUES (@name, @xml) ON CONFLICT (name) DO NOTHING", connection);
        command.Parameters.AddWithValue("name", friendlyName);
        command.Parameters.AddWithValue("xml", element.ToString(SaveOptions.DisableFormatting));
        command.ExecuteNonQuery();
    }
}
