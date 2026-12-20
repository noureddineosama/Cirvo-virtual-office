using System.Reflection;
using Cirvo.Domain.Common;
using Cirvo.Domain.Common.Identifiers;
using Cirvo.Domain.Platform.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cirvo.Infrastructure.Persistence.Context;

/// <summary>Model-wide conventions: entity discovery, keys, table names, column types. Per-entity shape lives in <c>Mapping/</c>.</summary>
public sealed partial class AppDbContext
{
    /// <summary>Default length for strings; specific columns below override it. jsonb columns are unbounded.</summary>
    private const int DefaultStringLength = 256;

    private static readonly Dictionary<string, int> StringLengths = new(StringComparer.Ordinal)
    {
        ["PhoneE164"] = 20,
        ["BoundPhoneE164"] = 20,
        ["Currency"] = 3,
        ["CostCurrency"] = 3,
        ["CountryCode"] = 2,
        ["TimeZoneId"] = 64,
        ["Language"] = 8,
        ["PreferredLanguage"] = 8,
        ["IpAddress"] = 64,
        ["TermsAcceptedIp"] = 64,
        ["Slug"] = 100,
        ["TokenHash"] = 128,
        ["CodeHash"] = 128,
        ["PasswordHash"] = 256,
        ["Body"] = 8000,
        ["Message"] = 4000,
        ["Reason"] = 1000,
        ["RejectionReason"] = 1000,
        ["SuspensionReason"] = 1000,
        ["RevokedReason"] = 1000,
        ["ReviewNote"] = 1000,
        ["CancelledReason"] = 1000,
        ["Notes"] = 2000,
        ["Description"] = 1000,
        ["RecordingConsentNotice"] = 4000,
        ["FailureMessage"] = 1000,
        ["UserAgent"] = 512,
        ["Value"] = 2000,
        ["UploadSessionUri"] = 2048,
        ["DriveWebLink"] = 2048,
        ["RefreshTokenEncrypted"] = 2048,
        ["SecretEncrypted"] = 1024,
        ["FolderPath"] = 1024,
        ["TempObjectKey"] = 1024,
        ["PdfObjectKey"] = 1024,
        ["ObjectKey"] = 1024,
        ["Scopes"] = 1024,
    };

    /// <summary>Adds every concrete entity of the Domain assembly to the model (no DbSet boilerplate).</summary>
    private static void RegisterDomainEntities(ModelBuilder modelBuilder)
    {
        foreach (var type in typeof(TenantId).Assembly.GetTypes().Where(IsEntity))
        {
            modelBuilder.Entity(type);
        }
    }

    private static bool IsEntity(Type type)
    {
        if (type is not { IsClass: true, IsAbstract: false } || type.IsGenericTypeDefinition)
        {
            return false;
        }

        if (type == typeof(RolePermission))
        {
            return true;
        }

        for (var t = type.BaseType; t is not null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Entity<>))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Tenant tables get the composite key (tenant_id, id); every table gets a plural snake_case name.</summary>
    private static void NormalizeKeysAndTables(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(e => !e.IsOwned() && e.BaseType is null).ToList())
        {
            var clr = entityType.ClrType;
            var builder = modelBuilder.Entity(clr);
            builder.ToTable(TableName(clr.Name));

            if (typeof(ITenantScoped).IsAssignableFrom(clr))
            {
                var key = entityType.FindPrimaryKey();
                if (key is null || (key.Properties.Count == 1 && key.Properties[0].Name == "Id"))
                {
                    builder.HasKey("TenantId", "Id");
                }
            }
        }
    }

    private static string TableName(string typeName)
    {
        var snake = string.Concat(typeName.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : char.ToLowerInvariant(c).ToString()));
        return snake switch
        {
            _ when snake.EndsWith('y') && snake.Length > 1 && !"aeiou".Contains(snake[^2], StringComparison.Ordinal) => snake[..^1] + "ies",
            _ when snake.EndsWith('s') || snake.EndsWith('x') || snake.EndsWith("ch", StringComparison.Ordinal) || snake.EndsWith("sh", StringComparison.Ordinal) => snake + "es",
            _ => snake + "s",
        };
    }

    /// <summary>String lengths and jsonb for <c>*Json</c> columns, applied after all relationships exist.</summary>
    private static void ApplyColumnConventions(ModelBuilder modelBuilder)
    {
        foreach (var property in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetProperties()).Where(p => p.ClrType == typeof(string)))
        {
            if (property.Name.EndsWith("Json", StringComparison.Ordinal))
            {
                property.SetColumnType("jsonb");
                property.SetMaxLength(null);
            }
            else if (StringLengths.TryGetValue(property.Name, out var length))
            {
                property.SetMaxLength(length);
            }
        }
    }

    private static void ConfigureColumnTypeConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>().HaveMaxLength(DefaultStringLength);
        configurationBuilder.Properties<decimal>().HavePrecision(18, 3);

        // Enums are stored as readable strings (stable across reordering); [Flags] enums stay integers.
        var enums = typeof(TenantId).Assembly.GetTypes().Where(t => t.IsEnum && t.GetCustomAttribute<FlagsAttribute>() is null);
        foreach (var enumType in enums)
        {
            var converter = typeof(Microsoft.EntityFrameworkCore.Storage.ValueConversion.EnumToStringConverter<>).MakeGenericType(enumType);
            configurationBuilder.Properties(enumType).HaveConversion(converter).HaveMaxLength(40);
        }
    }
}
