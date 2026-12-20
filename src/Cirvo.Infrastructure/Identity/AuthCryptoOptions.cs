namespace Cirvo.Infrastructure.Identity;

/// <summary>Cryptographic settings for password hashing (Argon2id + pepper) and keyed token hashing.</summary>
public sealed class AuthCryptoOptions
{
    public const string SectionName = "Auth";

    /// <summary>Server-side pepper mixed into Argon2id and HMAC token digests. Must come from secret store in production.</summary>
    public string PasswordPepper { get; set; } = string.Empty;

    /// <summary>OWASP minimum recommended Argon2id memory in KiB (19 MiB = 19456 KiB).</summary>
    public int Argon2MemoryKiB { get; set; } = 19_456;

    /// <summary>OWASP minimum recommended Argon2id iterations (2 with 19 MiB).</summary>
    public int Argon2Iterations { get; set; } = 2;

    /// <summary>OWASP recommended degree of parallelism.</summary>
    public int Argon2Parallelism { get; set; } = 1;
}
