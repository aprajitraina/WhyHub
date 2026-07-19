namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;

public sealed class AuthFlowTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public AuthFlowTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_Verify_Login_Refresh_Logout_ShouldSucceed()
    {
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password123!";

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            email,
            password,
            displayName = "Test User",
        });

        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        _factory.EmailSender.LastVerificationUrl.Should().NotBeNull();
        var verificationUri = new Uri(_factory.EmailSender.LastVerificationUrl!);
        var query = QueryHelpers.ParseQuery(verificationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        token.Should().NotBeNullOrWhiteSpace();

        var verifyResponse = await _client.PostAsJsonAsync("/api/v1/auth/verify-email", new
        {
            email,
            token,
        });

        verifyResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email,
            password,
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        tokens.Should().NotBeNull();
        tokens!.AccessToken.Should().NotBeNullOrWhiteSpace();
        tokens.RefreshToken.Should().NotBeNullOrWhiteSpace();

        var refreshResponse = await _client.PostAsJsonAsync("/api/v1/auth/refresh", new
        {
            refreshToken = tokens.RefreshToken,
        });

        refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var refreshed = await refreshResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        refreshed!.RefreshToken.Should().NotBe(tokens.RefreshToken);

        var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        logoutRequest.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", refreshed.AccessToken);
        logoutRequest.Content = JsonContent.Create(new { refreshToken = refreshed.RefreshToken });

        var logoutResponse = await _client.SendAsync(logoutRequest);
        logoutResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Login_ShouldReturnForbidden_WhenEmailNotVerified()
    {
        var email = $"unverified_{Guid.NewGuid():N}@example.com";

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            email,
            password = "Password123!",
            displayName = "Unverified User",
        });

        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email,
            password = "Password123!",
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var body = await loginResponse.Content.ReadAsStringAsync();
        body.Should().Contain("email-not-verified");
    }

    private sealed record AuthTokensResponse(
        string AccessToken,
        string RefreshToken,
        Guid SessionId,
        DateTimeOffset AccessTokenExpiresAt,
        DateTimeOffset RefreshTokenExpiresAt);
}
