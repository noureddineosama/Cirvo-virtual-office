using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Common.Identifiers;
using Microsoft.Extensions.Configuration;

namespace Cirvo.Infrastructure.Storage;

/// <summary>
/// Signed export storage backed by in-memory/temp storage with HMAC-SHA256 expiring download signatures.
/// Object storage (S3/MinIO) can be swapped behind <see cref="IExportStorage"/> without changing handlers.
/// </summary>
public sealed class LocalSignedExportStorage(IConfiguration configuration) : IExportStorage
{
    private readonly ConcurrentDictionary<string, string> _objects = new(StringComparer.Ordinal);
    private readonly byte[] _signingKey = DeriveSigningKey(configuration);

    public Task<string> SaveCsvAsync(TenantId tenantId, ExportJobId jobId, string csvContent, CancellationToken cancellationToken = default)
    {
        var key = $"t/{tenantId.Value:N}/exports/{jobId.Value:N}.csv";
        _objects[key] = csvContent;
        return Task.FromResult(key);
    }

    public Task<string?> ReadCsvAsync(string objectKey, CancellationToken cancellationToken = default) =>
        Task.FromResult(_objects.TryGetValue(objectKey, out var csv) ? csv : null);

    public string CreateSignature(TenantId tenantId, ExportJobId jobId, DateTimeOffset expiresAt)
    {
        var payload = $"{tenantId.Value:N}:{jobId.Value:N}:{expiresAt.ToUnixTimeSeconds()}";
        var hash = HMACSHA256.HashData(_signingKey, Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexStringLower(hash);
    }

    public bool ValidateSignature(TenantId tenantId, ExportJobId jobId, DateTimeOffset expiresAt, string signature)
    {
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var expected = CreateSignature(tenantId, jobId, expiresAt);
        var actualBytes = Encoding.UTF8.GetBytes(signature.Trim());
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        return actualBytes.Length == expectedBytes.Length && CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
    }

    private static byte[] DeriveSigningKey(IConfiguration configuration)
    {
        var secret = configuration["Jwt:SigningKey"]
            ?? configuration["Auth:Crypto:Pepper"]
            ?? "cirvo-export-signing-fallback-key";
        return SHA256.HashData(Encoding.UTF8.GetBytes("export-sig:" + secret));
    }
}
