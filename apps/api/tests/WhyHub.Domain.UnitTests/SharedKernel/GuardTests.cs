namespace WhyHub.Domain.UnitTests.SharedKernel;

using FluentAssertions;
using WhyHub.SharedKernel.Guards;

public class GuardTests
{
    [Fact]
    public void AgainstNullOrWhiteSpace_ShouldReturnValue_WhenValid()
    {
        var result = Guard.AgainstNullOrWhiteSpace("valid", nameof(GuardTests));

        result.Should().Be("valid");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AgainstNullOrWhiteSpace_ShouldThrow_WhenInvalid(string? value)
    {
        var act = () => Guard.AgainstNullOrWhiteSpace(value, "value");

        act.Should().Throw<ArgumentException>();
    }
}
