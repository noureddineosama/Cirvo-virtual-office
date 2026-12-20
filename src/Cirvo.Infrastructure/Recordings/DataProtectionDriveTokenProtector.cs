using Cirvo.Application.Common.Interfaces;
using Microsoft.AspNetCore.DataProtection;

namespace Cirvo.Infrastructure.Recordings;

/// <summary>Encrypts per-organization Drive refresh tokens using the PostgreSQL-backed ASP.NET Data Protection key ring.</summary>
public sealed class DataProtectionDriveTokenProtector(IDataProtectionProvider provider) : IDriveTokenProtector
{
    private readonly IDataProtector _protector = provider.CreateProtector("Cirvo.Drive.RefreshTokens.v1");

    public string Protect(string plaintext) => _protector.Protect(plaintext);

    public string Unprotect(string protectedText) => _protector.Unprotect(protectedText);
}
