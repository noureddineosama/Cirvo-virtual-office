using System.Collections.Concurrent;
using Cirvo.Application.Common.Interfaces;

namespace Cirvo.Infrastructure.Sms;

internal sealed class InMemoryDevOtpStore(TimeProvider clock) : IDevOtpStore
{
    private readonly ConcurrentDictionary<string, DevOtpRecord> _records = new(StringComparer.Ordinal);

    public void Record(string phoneE164, string code, string message) =>
        _records[phoneE164] = new DevOtpRecord(phoneE164, code, message, clock.GetUtcNow());

    public DevOtpRecord? GetLast(string phoneE164) =>
        _records.TryGetValue(phoneE164, out var record) ? record : null;
}
