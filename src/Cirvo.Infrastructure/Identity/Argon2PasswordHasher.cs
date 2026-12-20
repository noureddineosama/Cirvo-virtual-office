using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Cirvo.Application.Common.Interfaces;
using Konscious.Security.Cryptography;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.Identity;

/// <summary>
/// Argon2id + server-side pepper password hasher with PHC-format encoding and constant-time verification.
/// Includes a precomputed dummy hash so unknown-phone sign-in attempts execute identical cryptographic work.
/// </summary>
internal sealed class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltLength = 16;
    private const int HashLength = 32;
    private const string DevFallbackPepper = "cirvo-dev-only-password-pepper-never-use-in-production-0123456789";

    private readonly byte[] _pepper;
    private readonly int _memoryKiB;
    private readonly int _iterations;
    private readonly int _parallelism;
    private readonly string _dummyHash;

    public Argon2PasswordHasher(IOptions<AuthCryptoOptions> options)
    {
        var value = options.Value;
        var pepperText = string.IsNullOrWhiteSpace(value.PasswordPepper) ? DevFallbackPepper : value.PasswordPepper;
        _pepper = Encoding.UTF8.GetBytes(pepperText);
        _memoryKiB = Math.Max(4_096, value.Argon2MemoryKiB);
        _iterations = Math.Max(1, value.Argon2Iterations);
        _parallelism = Math.Max(1, value.Argon2Parallelism);
        _dummyHash = Hash("cirvo-dummy-password-for-timing-equalization!");
    }

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        var salt = RandomNumberGenerator.GetBytes(SaltLength);
        var digest = ComputeArgon2id(password, salt, _memoryKiB, _iterations, _parallelism);
        return FormattableString.Invariant(
            $"$argon2id$v=19$m={_memoryKiB},t={_iterations},p={_parallelism}${Convert.ToBase64String(salt)}${Convert.ToBase64String(digest)}");
    }

    public bool Verify(string password, string encodedHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(encodedHash))
        {
            return false;
        }

        if (!TryParse(encodedHash, out var memoryKiB, out var iterations, out var parallelism, out var salt, out var expected))
        {
            return false;
        }

        var actual = ComputeArgon2id(password, salt, memoryKiB, iterations, parallelism);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    public void VerifyDummy(string password) =>
        _ = Verify(string.IsNullOrEmpty(password) ? "x" : password, _dummyHash);

    private byte[] ComputeArgon2id(string password, byte[] salt, int memoryKiB, int iterations, int parallelism)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            KnownSecret = _pepper,
            MemorySize = memoryKiB,
            Iterations = iterations,
            DegreeOfParallelism = parallelism,
        };

        return argon2.GetBytes(HashLength);
    }

    private static bool TryParse(
        string encoded,
        out int memoryKiB,
        out int iterations,
        out int parallelism,
        out byte[] salt,
        out byte[] hash)
    {
        memoryKiB = 0;
        iterations = 0;
        parallelism = 0;
        salt = [];
        hash = [];

        var parts = encoded.Split('$', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 5 || !string.Equals(parts[0], "argon2id", StringComparison.Ordinal))
        {
            return false;
        }

        foreach (var kvp in parts[2].Split(','))
        {
            var pair = kvp.Split('=');
            if (pair.Length != 2 || !int.TryParse(pair[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) || parsed <= 0)
            {
                return false;
            }

            switch (pair[0])
            {
                case "m":
                    memoryKiB = parsed;
                    break;
                case "t":
                    iterations = parsed;
                    break;
                case "p":
                    parallelism = parsed;
                    break;
                default:
                    return false;
            }
        }

        if (memoryKiB <= 0 || iterations <= 0 || parallelism <= 0)
        {
            return false;
        }

        try
        {
            salt = Convert.FromBase64String(parts[3]);
            hash = Convert.FromBase64String(parts[4]);
            return salt.Length >= 8 && hash.Length == HashLength;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
