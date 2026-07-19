namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;

public sealed class UserManagementTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public UserManagementTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Profile_Settings_Avatar_Sessions_And_Activity_ShouldWork()
    {
        var auth = await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var profileResponse = await _client.GetAsync("/api/v1/users/me");
        profileResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var profile = await profileResponse.Content.ReadFromJsonAsync<UserProfileResponse>();
        profile.Should().NotBeNull();
        profile!.Email.Should().Be(auth.Email);
        profile.DisplayName.Should().Be(auth.DisplayName);
        profile.TimeZoneId.Should().Be("UTC");

        var updateProfileResponse = await _client.PutAsJsonAsync("/api/v1/users/me/profile", new
        {
            displayName = "Updated Name",
            bio = "Building WhyHub.",
        });

        updateProfileResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedProfile = await updateProfileResponse.Content.ReadFromJsonAsync<UserProfileResponse>();
        updatedProfile!.DisplayName.Should().Be("Updated Name");
        updatedProfile.Bio.Should().Be("Building WhyHub.");

        var updateSettingsResponse = await _client.PutAsJsonAsync("/api/v1/users/me/settings", new
        {
            timeZoneId = "Asia/Kolkata",
            locale = "en-IN",
        });

        updateSettingsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var settingsProfile = await updateSettingsResponse.Content.ReadFromJsonAsync<UserProfileResponse>();
        settingsProfile!.TimeZoneId.Should().Be("Asia/Kolkata");
        settingsProfile.Locale.Should().Be("en-IN");

        using var avatarContent = CreateAvatarMultipart();
        var uploadResponse = await _client.PostAsync("/api/v1/users/me/avatar", avatarContent);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var avatarProfile = await uploadResponse.Content.ReadFromJsonAsync<UserProfileResponse>();
        avatarProfile!.AvatarUrl.Should().NotBeNullOrWhiteSpace();

        var sessionsResponse = await _client.GetAsync("/api/v1/users/me/sessions");
        sessionsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var sessions = await sessionsResponse.Content.ReadFromJsonAsync<List<UserSessionResponse>>();
        sessions.Should().NotBeNull();
        sessions!.Should().ContainSingle();
        sessions[0].IsCurrent.Should().BeTrue();
        sessions[0].Id.Should().Be(auth.Tokens.SessionId);

        var activityResponse = await _client.GetAsync("/api/v1/users/me/activity?page=1&pageSize=10");
        activityResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var activity = await activityResponse.Content.ReadFromJsonAsync<PagedActivityResponse>();
        activity.Should().NotBeNull();
        activity!.TotalCount.Should().BeGreaterThanOrEqualTo(3);
        activity.Items.Should().Contain(item => item.EventType == "profile.updated");

        var secondLoginClient = _factory.CreateClient();
        var secondLoginResponse = await secondLoginClient.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = auth.Email,
            password = auth.Password,
        });

        secondLoginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var secondTokens = await secondLoginResponse.Content.ReadFromJsonAsync<AuthTestHelper.AuthTokensResponse>();

        var sessionsAfterSecondLogin = await _client.GetAsync("/api/v1/users/me/sessions");
        var sessionList = await sessionsAfterSecondLogin.Content.ReadFromJsonAsync<List<UserSessionResponse>>();
        sessionList!.Count.Should().Be(2);

        var revokeOthersResponse = await _client.PostAsync("/api/v1/users/me/sessions/revoke-others", null);
        revokeOthersResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var revokeResult = await revokeOthersResponse.Content.ReadFromJsonAsync<RevokeOthersResponse>();
        revokeResult!.RevokedCount.Should().Be(1);

        var refreshWithRevoked = await secondLoginClient.PostAsJsonAsync("/api/v1/auth/refresh", new
        {
            refreshToken = secondTokens!.RefreshToken,
        });

        refreshWithRevoked.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static MultipartFormDataContent CreateAvatarMultipart()
    {
        var pngBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==");

        var fileContent = new ByteArrayContent(pngBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        var multipart = new MultipartFormDataContent { { fileContent, "file", "avatar.png" } };
        return multipart;
    }

    private sealed record UserProfileResponse(
        Guid Id,
        string Email,
        string DisplayName,
        string? Bio,
        string? AvatarUrl,
        string TimeZoneId,
        string Locale,
        bool EmailVerified,
        DateTimeOffset CreatedAt,
        DateTimeOffset UpdatedAt);

    private sealed record UserSessionResponse(
        Guid Id,
        string? DeviceInfo,
        DateTimeOffset CreatedAt,
        DateTimeOffset ExpiresAt,
        bool IsCurrent);

    private sealed record UserActivityItemResponse(
        Guid Id,
        string EventType,
        string Description,
        DateTimeOffset OccurredAt);

    private sealed record PagedActivityResponse(
        IReadOnlyList<UserActivityItemResponse> Items,
        int Page,
        int PageSize,
        int TotalCount);

    private sealed record RevokeOthersResponse(int RevokedCount);
}
