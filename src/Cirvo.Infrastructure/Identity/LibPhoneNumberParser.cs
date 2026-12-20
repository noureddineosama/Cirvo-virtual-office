using Cirvo.Application.Common.Interfaces;
using PhoneNumbers;

namespace Cirvo.Infrastructure.Identity;

/// <summary>Strict E.164 phone parser powered by libphonenumber.</summary>
internal sealed class LibPhoneNumberParser : IPhoneNumberParser
{
    private static readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();

    public bool TryParseE164(string? input, out string e164, out string regionCode)
    {
        e164 = string.Empty;
        regionCode = string.Empty;

        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var trimmed = input.Trim();
        if (!trimmed.StartsWith('+'))
        {
            return false;
        }

        try
        {
            var parsed = Util.Parse(trimmed, defaultRegion: null);
            if (!Util.IsValidNumber(parsed))
            {
                return false;
            }

            e164 = Util.Format(parsed, PhoneNumberFormat.E164);
            regionCode = Util.GetRegionCodeForNumber(parsed) ?? string.Empty;
            return !string.IsNullOrEmpty(regionCode);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}
