namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;

public sealed class ChatFlowTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public ChatFlowTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Members_CanExchangeMessages_And_GuestCannotSend()
    {
        var owner = await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Chat Space",
            description = "Messaging workspace",
        });

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        var memberEmail = $"member_{Guid.NewGuid():N}@example.com";
        var inviteResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/invitations", new
        {
            email = memberEmail,
            role = "Member",
        });

        inviteResponse.EnsureSuccessStatusCode();
        _factory.EmailSender.LastInvitationUrl.Should().NotBeNull();

        var memberClient = _factory.CreateClient();
        await RegisterVerifyAndLoginAsync(memberClient, memberEmail, "Password123!", "Member User");

        var invitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var query = QueryHelpers.ParseQuery(invitationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());

        var acceptResponse = await memberClient.PostAsJsonAsync("/api/v1/invitations/accept", new { token });
        acceptResponse.EnsureSuccessStatusCode();

        var sendResponse = await memberClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/messages", new
        {
            content = "Hello from member",
        });

        sendResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var sentMessage = await sendResponse.Content.ReadFromJsonAsync<MessageResponse>();
        sentMessage!.Content.Should().Be("Hello from member");
        sentMessage.SenderDisplayName.Should().Be("Member User");

        var listResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/messages");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var messages = await listResponse.Content.ReadFromJsonAsync<PagedMessagesResponse>();
        messages!.Items.Should().ContainSingle(message => message.Content == "Hello from member");

        var readResponse = await _client.PostAsJsonAsync(
            $"/api/v1/spaces/{space.Id}/messages/{sentMessage.Id}/read",
            new { });

        readResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var guestEmail = $"guest_{Guid.NewGuid():N}@example.com";
        var guestInviteResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/invitations", new
        {
            email = guestEmail,
            role = "Guest",
        });

        guestInviteResponse.EnsureSuccessStatusCode();
        _factory.EmailSender.LastInvitationUrl.Should().NotBeNull();

        var guestClient = _factory.CreateClient();
        await RegisterVerifyAndLoginAsync(guestClient, guestEmail, "Password123!", "Guest User");

        var guestInvitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var guestQuery = QueryHelpers.ParseQuery(guestInvitationUri.Query);
        var guestToken = Uri.UnescapeDataString(guestQuery["token"].ToString());
        var guestAcceptResponse = await guestClient.PostAsJsonAsync("/api/v1/invitations/accept", new { token = guestToken });
        guestAcceptResponse.EnsureSuccessStatusCode();

        var guestListResponse = await guestClient.GetAsync($"/api/v1/spaces/{space.Id}/messages");
        guestListResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var guestSendResponse = await guestClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/messages", new
        {
            content = "Guest should not send",
        });

        guestSendResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task RegisterVerifyAndLoginAsync(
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
        var verificationQuery = QueryHelpers.ParseQuery(verificationUri.Query);
        var verificationToken = Uri.UnescapeDataString(verificationQuery["token"].ToString());

        var verifyResponse = await client.PostAsJsonAsync("/api/v1/auth/verify-email", new
        {
            email,
            token = verificationToken,
        });

        verifyResponse.EnsureSuccessStatusCode();

        var loginResponse = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        loginResponse.EnsureSuccessStatusCode();
        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTestHelper.AuthTokensResponse>();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name, string Slug, string CurrentUserRole);

    private sealed record MessageResponse(
        Guid Id,
        Guid SpaceId,
        Guid SenderId,
        string SenderDisplayName,
        string Content,
        bool IsDeleted,
        DateTimeOffset CreatedAt);

    private sealed record PagedMessagesResponse(IReadOnlyList<MessageResponse> Items, int Page, int PageSize, int TotalCount);
}
