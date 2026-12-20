using System.Globalization;
using Cirvo.Domain.Results;

namespace Cirvo.Application.Common.Interfaces;

/// <summary>Resolves the user-facing message of an <see cref="Error"/> for a culture; falls back to the error's own description.</summary>
public interface IErrorLocalizer
{
    string Localize(Error error, CultureInfo? culture = null);
}
