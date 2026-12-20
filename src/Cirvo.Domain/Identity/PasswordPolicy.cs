namespace Cirvo.Domain.Identity;

/// <summary>
/// Single password rule shared by registration/activation, password reset, and admin-created accounts:
/// minimum 12 characters, no arbitrary composition rules that weaken memorability.
/// </summary>
public static class PasswordPolicy
{
    public const int MinimumLength = 12;
    public const int MaximumLength = 128;

    public static bool IsSatisfied(string? password) =>
        !string.IsNullOrWhiteSpace(password)
        && password.Length >= MinimumLength
        && password.Length <= MaximumLength;
}
