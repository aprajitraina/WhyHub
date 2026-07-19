namespace WhyHub.Domain.UnitTests.Users;

using FluentAssertions;
using WhyHub.Domain.Users;

public class UserTests
{
    [Fact]
    public void Create_ShouldNormalizeEmailToLowercase()
    {
        var user = User.Create(
            Guid.NewGuid(),
            "  User@Example.COM ",
            "hash",
            "Test User");

        user.Email.Should().Be("user@example.com");
        user.DisplayName.Should().Be("Test User");
        user.EmailVerified.Should().BeFalse();
    }

    [Fact]
    public void UpdateProfile_ShouldUpdateDisplayNameAndBio()
    {
        var user = User.Create(Guid.NewGuid(), "user@example.com", "hash", "Original");

        user.UpdateProfile("Updated Name", "Hello bio");

        user.DisplayName.Should().Be("Updated Name");
        user.Bio.Should().Be("Hello bio");
    }

    [Fact]
    public void UpdateSettings_ShouldUpdateTimeZoneAndLocale()
    {
        var user = User.Create(Guid.NewGuid(), "user@example.com", "hash", "Original");

        user.UpdateSettings("Asia/Kolkata", "en-IN");

        user.TimeZoneId.Should().Be("Asia/Kolkata");
        user.Locale.Should().Be("en-IN");
    }
}
