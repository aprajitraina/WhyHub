namespace WhyHub.Api.IntegrationTests;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;

internal static class AuthTestHelper
{
    public static async Task<AuthenticatedUserContext> RegisterVerifyAndLoginAsync(
        HttpClient client,
        WhyHubWebApplicationFactory factory)
    {
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password123!";
        var displayName = "Integration User";

        var registerResponse = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            email,
            password,
            displayName,
        });

        registerResponse.EnsureSuccessStatusCode();

        factory.EmailSender.LastVerificationUrl.Should().NotBeNull();
        var verificationUri = new Uri(factory.EmailSender.LastVerificationUrl!);
        var query = QueryHelpers.ParseQuery(verificationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        var verifyResponse = await client.PostAsJsonAsync("/api/v1/auth/verify-email", new
        {
            email,
            token,
        });

        verifyResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email,
            password,
        });

        loginResponse.EnsureSuccessStatusCode();
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        tokens.Should().NotBeNull();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);

        return new AuthenticatedUserContext(email, password, displayName, tokens);
    }

    public static async Task<AuthenticatedUserContext> RegisterVerifyAndLoginAsync(
        HttpClient client,
        WhyHubWebApplicationFactory factory,
        string email,
        string password,
        string displayName)
    {
        var registerResponse = await client.PostAsJsonAsync("/api/v1/auth/register", new
        {
            email,
            password,
            displayName,
        });

        registerResponse.EnsureSuccessStatusCode();

        factory.EmailSender.LastVerificationUrl.Should().NotBeNull();
        var verificationUri = new Uri(factory.EmailSender.LastVerificationUrl!);
        var query = QueryHelpers.ParseQuery(verificationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        var verifyResponse = await client.PostAsJsonAsync("/api/v1/auth/verify-email", new
        {
            email,
            token,
        });

        verifyResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email,
            password,
        });

        loginResponse.EnsureSuccessStatusCode();
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokensResponse>();
        tokens.Should().NotBeNull();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);

        return new AuthenticatedUserContext(email, password, displayName, tokens);
    }

    internal sealed record AuthTokensResponse(
        string AccessToken,
        string RefreshToken,
        Guid SessionId,
        DateTimeOffset AccessTokenExpiresAt,
        DateTimeOffset RefreshTokenExpiresAt);

    internal sealed record AuthenticatedUserContext(
        string Email,
        string Password,
        string DisplayName,
        AuthTokensResponse Tokens);
}
