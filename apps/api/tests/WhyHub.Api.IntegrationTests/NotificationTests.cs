namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;

public sealed class NotificationTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly WhyHubWebApplicationFactory _factory;

    public NotificationTests(WhyHubWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task InvitesMentionsAndTaskAssignments_ShouldCreateNotifications()
    {
        var memberEmail = $"member_{Guid.NewGuid():N}@example.com";
        var memberPassword = "Password123!";
        var memberDisplayName = "TaskAssignee";

        using var memberClient = _factory.CreateClient();
        await AuthTestHelper.RegisterVerifyAndLoginAsync(
            memberClient,
            _factory,
            memberEmail,
            memberPassword,
            memberDisplayName);

        var memberProfile = await memberClient.GetFromJsonAsync<UserProfileResponse>("/api/v1/users/me");

        using var ownerClient = _factory.CreateClient();
        await AuthTestHelper.RegisterVerifyAndLoginAsync(ownerClient, _factory);

        var createSpaceResponse = await ownerClient.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Notification Space",
            description = "Notifications workspace",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        var inviteResponse = await ownerClient.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/invitations", new
        {
            email = memberEmail,
            role = "Member",
        });

        inviteResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var inviteNotifications = await memberClient.GetFromJsonAsync<PagedNotificationsResponse>("/api/v1/notifications");
        inviteNotifications!.Items.Should().ContainSingle(item => item.Type == "space.invitation");

        _factory.EmailSender.LastInvitationUrl.Should().NotBeNull();
        var invitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var query = QueryHelpers.ParseQuery(invitationUri.Query);
        var invitationToken = Uri.UnescapeDataString(query["token"].ToString());

        var acceptResponse = await memberClient.PostAsJsonAsync("/api/v1/invitations/accept", new
        {
            token = invitationToken,
        });

        acceptResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var createTaskResponse = await ownerClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/tasks", new
        {
            title = "Review notifications",
            assigneeId = memberProfile!.Id,
        });

        createTaskResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var taskNotifications = await memberClient.GetFromJsonAsync<PagedNotificationsResponse>(
            "/api/v1/notifications?unreadOnly=true");
        taskNotifications!.Items.Should().Contain(item => item.Type == "task.assigned");

        var mentionResponse = await ownerClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/messages", new
        {
            content = "Please review this @TaskAssignee",
        });

        mentionResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var mentionNotifications = await memberClient.GetFromJsonAsync<PagedNotificationsResponse>(
            "/api/v1/notifications?unreadOnly=true");
        mentionNotifications!.Items.Should().Contain(item => item.Type == "chat.mention");

        var unreadCount = await memberClient.GetFromJsonAsync<UnreadCountResponse>("/api/v1/notifications/unread-count");
        unreadCount!.Count.Should().BeGreaterThanOrEqualTo(3);

        var notificationToRead = mentionNotifications.Items.First(item => item.Type == "chat.mention");
        var markReadResponse = await memberClient.PostAsync(
            $"/api/v1/notifications/{notificationToRead.Id}/read",
            null);

        markReadResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var markAllReadResponse = await memberClient.PostAsync("/api/v1/notifications/read-all", null);
        markAllReadResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var clearedUnread = await memberClient.GetFromJsonAsync<UnreadCountResponse>("/api/v1/notifications/unread-count");
        clearedUnread!.Count.Should().Be(0);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name);

    private sealed record UserProfileResponse(Guid Id, string Email, string DisplayName);

    private sealed record PagedNotificationsResponse(
        IReadOnlyList<NotificationResponse> Items,
        int Page,
        int PageSize,
        int TotalCount);

    private sealed record NotificationResponse(Guid Id, string Type, string Title, bool IsRead);

    private sealed record UnreadCountResponse(int Count);
}
