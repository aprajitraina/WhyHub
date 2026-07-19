namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

public sealed class NoteManagementTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public NoteManagementTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Notes_AutosaveVersioning_And_GuestReadOnly_ShouldWork()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Notes Space",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        var createNoteResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/notes", new
        {
            title = "Planning doc",
            contentMarkdown = "# Sprint goals\n\n- Ship notes",
        });

        createNoteResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var note = await createNoteResponse.Content.ReadFromJsonAsync<NoteDetailResponse>();
        note!.CurrentVersion.Should().Be(1);

        var autosaveResponse = await _client.PatchAsJsonAsync($"/api/v1/spaces/{space.Id}/notes/{note.Id}", new
        {
            title = "Planning doc",
            contentMarkdown = "# Sprint goals\n\n- Ship notes\n- Add autosave",
        });

        autosaveResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedNote = await autosaveResponse.Content.ReadFromJsonAsync<NoteDetailResponse>();
        updatedNote!.CurrentVersion.Should().Be(2);

        var versionsResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/notes/{note.Id}/versions");
        versionsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var versions = await versionsResponse.Content.ReadFromJsonAsync<List<NoteVersionResponse>>();
        versions!.Should().HaveCount(2);
        versions[0].VersionNumber.Should().Be(2);

        var titleOnlyResponse = await _client.PatchAsJsonAsync($"/api/v1/spaces/{space.Id}/notes/{note.Id}", new
        {
            title = "Planning doc v2",
            contentMarkdown = "# Sprint goals\n\n- Ship notes\n- Add autosave",
        });

        titleOnlyResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var titleOnlyNote = await titleOnlyResponse.Content.ReadFromJsonAsync<NoteDetailResponse>();
        titleOnlyNote!.Title.Should().Be("Planning doc v2");
        titleOnlyNote.CurrentVersion.Should().Be(2);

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

        var guestListResponse = await guestClient.GetAsync($"/api/v1/spaces/{space.Id}/notes");
        guestListResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var guestCreateResponse = await guestClient.PostAsJsonAsync($"/api/v1/spaces/{space.Id}/notes", new
        {
            title = "Blocked",
            contentMarkdown = "Guest cannot create",
        });

        guestCreateResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name);

    private sealed record NoteDetailResponse(Guid Id, string Title, int CurrentVersion);

    private sealed record NoteVersionResponse(int VersionNumber, string ContentMarkdown);
}
