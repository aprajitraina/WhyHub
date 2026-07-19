namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

public sealed class TaskManagementTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public TaskManagementTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task KanbanFlow_And_GuestReadOnly_ShouldWork()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Tasks Space",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        var createTaskResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/tasks", new
        {
            title = "Prepare release",
            description = "Checklist for launch",
            status = "Todo",
            priority = "High",
        });

        createTaskResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var task = await createTaskResponse.Content.ReadFromJsonAsync<TaskResponse>();
        task!.Status.Should().Be("Todo");
        task.Priority.Should().Be("High");

        var moveResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/tasks/{task.Id}/move", new
        {
            status = "InProgress",
            sortOrder = 0,
        });

        moveResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var movedTask = await moveResponse.Content.ReadFromJsonAsync<TaskResponse>();
        movedTask!.Status.Should().Be("InProgress");

        var listResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/tasks");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var tasks = await listResponse.Content.ReadFromJsonAsync<List<TaskResponse>>();
        tasks!.Should().ContainSingle(item => item.Id == task.Id && item.Status == "InProgress");

        var guestEmail = $"guest_{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/invitations", new
        {
            email = guestEmail,
            role = "Guest",
        });

        var guestClient = _factory.CreateClient();
        await AuthTestHelper.RegisterVerifyAndLoginAsync(guestClient, _factory, guestEmail, "Password123!", "Guest User");

        var invitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(invitationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());
        await guestClient.PostAsJsonAsync("/api/v1/invitations/accept", new { token });

        var guestListResponse = await guestClient.GetAsync($"/api/v1/spaces/{space.Id}/tasks");
        guestListResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var guestCreateResponse = await guestClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/tasks", new
        {
            title = "Blocked",
            status = "Todo",
        });

        guestCreateResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name);

    private sealed record TaskResponse(Guid Id, string Status, string Priority);
}
