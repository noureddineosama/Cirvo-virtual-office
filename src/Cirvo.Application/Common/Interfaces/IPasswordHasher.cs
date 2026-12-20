namespace Cirvo.Application.Common.Interfaces;

/// <summary>Argon2id + server-side pepper password hashing. Constant-time verification.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string encodedHash);

    /// <summary>Runs a full Argon2id verification against a dummy hash so unknown-phone responses take the same time as wrong-password responses.</summary>
    void VerifyDummy(string password);
}
