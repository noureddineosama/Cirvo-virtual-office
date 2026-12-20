using Cirvo.Application.Common.Interfaces;
using Cirvo.Application.Common.Models;
using StackExchange.Redis;

namespace Cirvo.Infrastructure.Redis;

/// <summary>
/// Sliding-window log in a sorted set, evaluated atomically in Lua so concurrent API instances can never overshoot the limit.
/// Uses Redis server time, so the window is not affected by clock skew between instances.
/// </summary>
internal sealed class RedisRateLimiter(IConnectionMultiplexer redis) : IRateLimiter
{
    private const string Script = """
        local now = tonumber(redis.call('TIME')[1]) * 1000 + math.floor(tonumber(redis.call('TIME')[2]) / 1000)
        local window = tonumber(ARGV[1])
        local limit = tonumber(ARGV[2])
        redis.call('ZREMRANGEBYSCORE', KEYS[1], 0, now - window)
        local count = redis.call('ZCARD', KEYS[1])
        if count < limit then
          redis.call('ZADD', KEYS[1], now, ARGV[3])
          redis.call('PEXPIRE', KEYS[1], window)
          return {1, limit - count - 1, 0}
        end
        local oldest = redis.call('ZRANGE', KEYS[1], 0, 0, 'WITHSCORES')
        return {0, 0, tonumber(oldest[2]) + window - now}
        """;

    public async Task<RateLimitResult> TryAcquireAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken = default)
    {
        var result = (RedisResult[])(await redis.GetDatabase().ScriptEvaluateAsync(
            Script,
            [(RedisKey)$"rl:{key}"],
            [(RedisValue)(long)window.TotalMilliseconds, (RedisValue)limit, (RedisValue)Guid.NewGuid().ToString("N")]))!;

        var allowed = (long)result[0] == 1;
        return new RateLimitResult(allowed, (int)(long)result[1], TimeSpan.FromMilliseconds(Math.Max(0, (long)result[2])));
    }
}
