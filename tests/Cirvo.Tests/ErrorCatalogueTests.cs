using System.Globalization;
using System.Text.RegularExpressions;
using Cirvo.Application.Common.Errors;
using Cirvo.Domain.Results;
using FluentAssertions;

namespace Cirvo.Tests;

public partial class ErrorCatalogueTests
{
    [GeneratedRegex("^[a-z]+(_[a-z]+)*\\.[a-z]+(_[a-z]+)*$")]
    private static partial Regex CodeFormat();

    private static IEnumerable<string> AllCodes() =>
        typeof(ErrorCodes).GetNestedTypes()
            .SelectMany(t => t.GetFields())
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);

    [Fact]
    public void Every_declared_code_has_english_and_arabic_text()
    {
        var missing = AllCodes().Where(c => !ErrorCatalogue.Entries.TryGetValue(c, out var t) || string.IsNullOrWhiteSpace(t.English) || string.IsNullOrWhiteSpace(t.Arabic));
        missing.Should().BeEmpty();
    }

    [Fact]
    public void The_catalogue_contains_no_undeclared_codes()
    {
        ErrorCatalogue.Entries.Keys.Except(AllCodes()).Should().BeEmpty("every catalogue entry must be a declared constant");
    }

    [Fact]
    public void Codes_are_unique_and_follow_the_area_dot_snake_case_format()
    {
        var codes = AllCodes().ToList();
        codes.Should().OnlyHaveUniqueItems();
        codes.Where(c => !CodeFormat().IsMatch(c)).Should().BeEmpty();
    }

    [Fact]
    public void Arabic_text_contains_arabic_letters()
    {
        var notArabic = ErrorCatalogue.Entries.Where(e => !e.Value.Arabic.Any(c => c is >= '\u0600' and <= '\u06FF')).Select(e => e.Key);
        notArabic.Should().BeEmpty("Arabic entries must actually be Arabic (technical names such as Google Drive may be mixed in)");
    }

    [Fact]
    public void Localizer_picks_the_language_and_falls_back_to_the_error_description()
    {
        var localizer = new ErrorLocalizer();
        var known = Error.Unauthorized(ErrorCodes.Auth.Unauthenticated, "internal text");

        localizer.Localize(known, CultureInfo.GetCultureInfo("en")).Should().Be("Please sign in to continue.");
        localizer.Localize(known, CultureInfo.GetCultureInfo("ar-EG")).Should().Contain("تسجيل");
        localizer.Localize(Error.Failure("unknown.code", "fallback text"), CultureInfo.GetCultureInfo("ar")).Should().Be("fallback text");
    }
}
