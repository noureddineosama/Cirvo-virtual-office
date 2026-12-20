namespace Cirvo.Application.Common.Interfaces;

/// <summary>Encrypts and decrypts per-organization Google Drive refresh tokens at rest.</summary>
public interface IDriveTokenProtector
{
    string Protect(string plaintext);

    string Unprotect(string protectedText);
}
