using System.Globalization;
using Cirvo.Application.Common.Interfaces;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Common.Errors;

public sealed class ErrorLocalizer : IErrorLocalizer
{
    public string Localize(Error error, CultureInfo? culture = null)
    {
        if (!ErrorCatalogue.Entries.TryGetValue(error.Code, out var text))
        {
            return error.Description;
        }

        return (culture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName == "ar" ? text.Arabic : text.English;
    }
}
