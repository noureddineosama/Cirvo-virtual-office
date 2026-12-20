using Cirvo.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cirvo.Infrastructure.Sms;

/// <summary>
/// Production SMS guard implementing anti-SMS-pumping controls: destination country allow-list,
/// Redis global per-minute and daily caps, and an in-process circuit breaker so SMS provider outages
/// never degrade password login or cascade across the API.
/// </summary>
internal sealed class GuardedSmsSender(
    ISmsTransport transport,
    IPhoneNumberParser phoneParser,
    IRateLimiter rateLimiter,
    TimeProvider clock,
    IOptions<SmsOptions> options,
    ILogger<GuardedSmsSender> logger) : ISmsSender
{
    private readonly SmsOptions _options = options.Value;
    private readonly Lock _circuitLock = new();
    private int _consecutiveFailures;
    private DateTimeOffset? _circuitOpenUntil;

    public async Task SendAsync(string phoneE164, string message, CancellationToken cancellationToken)
    {
        if (!phoneParser.TryParseE164(phoneE164, out var normalized, out var region))
        {
            logger.LogWarning("Rejected SMS to invalid phone format");
            return;
        }

        if (_options.AllowedRegions.Length > 0
            && !_options.AllowedRegions.Contains(region, StringComparer.OrdinalIgnoreCase))
        {
            logger.LogWarning("Blocked SMS to disallowed region {Region}", region);
            return;
        }

        var minuteCap = await rateLimiter.TryAcquireAsync("sms:global:min", _options.GlobalPerMinuteCap, TimeSpan.FromMinutes(1), cancellationToken);
        if (!minuteCap.Allowed)
        {
            logger.LogWarning("Global per-minute SMS cap reached");
            throw new InvalidOperationException("Global per-minute SMS cap reached.");
        }

        var dailyCap = await rateLimiter.TryAcquireAsync("sms:global:day", _options.GlobalDailyCap, TimeSpan.FromDays(1), cancellationToken);
        if (!dailyCap.Allowed)
        {
            logger.LogWarning("Global daily SMS cap reached");
            throw new InvalidOperationException("Global daily SMS cap reached.");
        }

        var now = clock.GetUtcNow();
        lock (_circuitLock)
        {
            if (_circuitOpenUntil is { } until && until > now)
            {
                logger.LogWarning("SMS circuit breaker is open until {OpenUntil}", until);
                throw new InvalidOperationException("SMS circuit breaker is open.");
            }
        }

        try
        {
            await transport.DeliverAsync(normalized, message, cancellationToken);
            lock (_circuitLock)
            {
                _consecutiveFailures = 0;
                _circuitOpenUntil = null;
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            lock (_circuitLock)
            {
                _consecutiveFailures++;
                if (_consecutiveFailures >= _options.CircuitBreakerFailureThreshold)
                {
                    _circuitOpenUntil = clock.GetUtcNow().AddSeconds(_options.CircuitBreakerOpenSeconds);
                    logger.LogError(ex, "SMS circuit breaker opened for {Seconds}s after {Failures} consecutive failures",
                        _options.CircuitBreakerOpenSeconds, _consecutiveFailures);
                }
            }

            throw;
        }
    }
}
