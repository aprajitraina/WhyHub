namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;

public sealed class SpaceManagementTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public SpaceManagementTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task InviteFlow_And_Rbac_ShouldWork()
    {
        var owner = await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Product Team",
            description = "Core workspace",
        });

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();
        space!.CurrentUserRole.Should().Be("Owner");

        var inviteeEmail = $"invitee_{Guid.NewGuid():N}@example.com";
        var inviteResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/invitations", new
        {
            email = inviteeEmail,
            role = "Member",
        });

        inviteResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        _factory.EmailSender.LastInvitationUrl.Should().NotBeNull();

        var inviteeClient = _factory.CreateClient();
        var invitee = await RegisterVerifyAndLoginAsync(
            inviteeClient,
            inviteeEmail,
            "Password123!",
            "Invitee User");

        var invitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var query = QueryHelpers.ParseQuery(invitationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        var acceptResponse = await inviteeClient.PostAsJsonAsync("/api/v1/invitations/accept", new { token });
        acceptResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var membersResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/members");
        membersResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var members = await membersResponse.Content.ReadFromJsonAsync<List<SpaceMemberResponse>>();
        members!.Should().HaveCount(2);
        members.Should().Contain(member => member.Email == inviteeEmail && member.Role == "Member");

        var guestInviteResponse = await inviteeClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/invitations", new
        {
            email = $"blocked_{Guid.NewGuid():N}@example.com",
            role = "Guest",
        });

        guestInviteResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var transferResponse = await _client.PostAsJsonAsync(
            $"/api/v1/spaces/{space.Id}/transfer-ownership",
            new { newOwnerId = invitee.UserId });

        transferResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var updatedSpace = await _client.GetFromJsonAsync<SpaceDetailResponse>($"/api/v1/spaces/{space.Id}");
        updatedSpace!.CurrentUserRole.Should().Be("Admin");
    }

    private async Task<RegisteredUser> RegisterVerifyAndLoginAsync(
        HttpClient client,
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

        _factory.EmailSender.LastVerificationUrl.Should().NotBeNull();
        var verificationUri = new Uri(_factory.EmailSender.LastVerificationUrl!);
        var query = QueryHelpers.ParseQuery(verificationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        var verifyResponse = await client.PostAsJsonAsync("/api/v1/auth/verify-email", new { email, token });
        verifyResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        loginResponse.EnsureSuccessStatusCode();
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTestHelper.AuthTokensResponse>();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);

        var profile = await client.GetFromJsonAsync<UserProfileResponse>("/api/v1/users/me");
        return new RegisteredUser(profile!.Id, email);
    }

    private sealed record RegisteredUser(Guid UserId, string Email);

    private sealed record SpaceDetailResponse(
        Guid Id,
        Guid OwnerId,
        string Name,
        string Slug,
        string? Description,
        string CurrentUserRole,
        DateTimeOffset CreatedAt,
        DateTimeOffset UpdatedAt);

    private sealed record SpaceMemberResponse(
        Guid UserId,
        string Email,
        string DisplayName,
        string Role,
        DateTimeOffset JoinedAt);

    private sealed record UserProfileResponse(Guid Id, string Email);
}
