using Cirvo.Domain.Results;
using FluentAssertions;

namespace Cirvo.Tests;

public class ResultTests
{
    [Fact]
    public void Success_has_no_error_and_exposes_value()
    {
        Result<int> result = 42;
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void Failure_hides_value()
    {
        Result<int> result = Error.NotFound("x.not_found", "nope");
        result.IsFailure.Should().BeTrue();
        FluentActions.Invoking(() => result.Value).Should().Throw<InvalidOperationException>();
    }
}
