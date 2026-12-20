namespace Cirvo.Application.Common.Interfaces;

/// <summary>Parses and validates E.164 phone numbers using libphonenumber.</summary>
public interface IPhoneNumberParser
{
    /// <summary>Returns true when <paramref name="input"/> is a valid E.164 phone number and outputs its canonical E.164 form and ISO-3166 alpha-2 region code.</summary>
    bool TryParseE164(string? input, out string e164, out string regionCode);
}
