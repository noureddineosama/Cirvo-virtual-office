using System.Text;
using System.Text.Json;

namespace Cirvo.Application.Common.Helpers;

/// <summary>Opaque Base64Url cursor encoder/decoder for keyset pagination (default limit 50, max 200).</summary>
public static class CursorCodec
{
    public const int DefaultLimit = 50;
    public const int MaxLimit = 200;

    public static int NormalizeLimit(int? limit) =>
        limit is null or <= 0 ? DefaultLimit : Math.Min(limit.Value, MaxLimit);

    public static string Encode(DateTimeOffset timestamp, Guid id)
    {
        var json = JsonSerializer.Serialize(new Token(timestamp.UtcTicks, id));
        var bytes = Encoding.UTF8.GetBytes(json);
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static bool TryDecode(string? cursor, out DateTimeOffset timestamp, out Guid id)
    {
        timestamp = default;
        id = default;
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return false;
        }

        try
        {
            var padded = cursor.Replace('-', '+').Replace('_', '/');
            padded = (padded.Length % 4) switch
            {
                2 => padded + "==",
                3 => padded + "=",
                _ => padded,
            };

            var bytes = Convert.FromBase64String(padded);
            var token = JsonSerializer.Deserialize<Token>(Encoding.UTF8.GetString(bytes));
            if (token is null)
            {
                return false;
            }

            timestamp = new DateTimeOffset(token.Ticks, TimeSpan.Zero);
            id = token.Id;
            return true;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    private sealed record Token(long Ticks, Guid Id);
}
