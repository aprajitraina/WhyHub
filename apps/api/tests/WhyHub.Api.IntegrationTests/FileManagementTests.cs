namespace WhyHub.Api.IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using FluentAssertions;

public sealed class FileManagementTests : IClassFixture<WhyHubWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly WhyHubWebApplicationFactory _factory;

    public FileManagementTests(WhyHubWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task UploadDownloadVersioning_And_FolderOrganization_ShouldWork()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Files Space",
            description = "File storage workspace",
        });

        createSpaceResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();

        var createFolderResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/folders", new
        {
            name = "Documents",
        });

        createFolderResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var folder = await createFolderResponse.Content.ReadFromJsonAsync<FolderResponse>();

        using var uploadContent = new MultipartFormDataContent();
        var fileBytes = Encoding.UTF8.GetBytes("hello files");
        uploadContent.Add(new ByteArrayContent(fileBytes), "file", "notes.txt");

        var uploadResponse = await _client.PostAsync(
            $"/api/v1/spaces/{space.Id}/files?folderId={folder!.Id}",
            uploadContent);

        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var uploadedFile = await uploadResponse.Content.ReadFromJsonAsync<FileItemResponse>();
        uploadedFile!.Name.Should().Be("notes.txt");
        uploadedFile.CurrentVersion.Should().Be(1);

        var listResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/files?folderId={folder.Id}");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var listed = await listResponse.Content.ReadFromJsonAsync<PagedFilesResponse>();
        listed!.Items.Should().ContainSingle(file => file.Id == uploadedFile.Id);

        var downloadResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/files/{uploadedFile.Id}/download");
        downloadResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var downloaded = await downloadResponse.Content.ReadAsStringAsync();
        downloaded.Should().Be("hello files");

        using var versionContent = new MultipartFormDataContent();
        versionContent.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("hello version 2")), "file", "notes.txt");

        var versionResponse = await _client.PostAsync(
            $"/api/v1/spaces/{space.Id}/files/{uploadedFile.Id}/versions",
            versionContent);

        versionResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var versionedFile = await versionResponse.Content.ReadFromJsonAsync<FileItemResponse>();
        versionedFile!.CurrentVersion.Should().Be(2);

        var versionsResponse = await _client.GetAsync($"/api/v1/spaces/{space.Id}/files/{uploadedFile.Id}/versions");
        versionsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var versions = await versionsResponse.Content.ReadFromJsonAsync<List<FileVersionResponse>>();
        versions!.Should().HaveCount(2);

        var downloadV1Response = await _client.GetAsync(
            $"/api/v1/spaces/{space.Id}/files/{uploadedFile.Id}/download?version=1");

        downloadV1Response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await downloadV1Response.Content.ReadAsStringAsync()).Should().Be("hello files");
    }

    [Fact]
    public async Task Guest_ShouldNotUploadFiles()
    {
        await AuthTestHelper.RegisterVerifyAndLoginAsync(_client, _factory);

        var createSpaceResponse = await _client.PostAsJsonAsync("/api/v1/spaces", new
        {
            name = "Guest Files Space",
        });

        var space = await createSpaceResponse.Content.ReadFromJsonAsync<SpaceDetailResponse>();
        var guestEmail = $"guest_{Guid.NewGuid():N}@example.com";

        var inviteResponse = await _client.PostAsJsonAsync($"/api/v1/spaces/{space!.Id}/invitations", new
        {
            email = guestEmail,
            role = "Guest",
        });

        inviteResponse.EnsureSuccessStatusCode();
        _factory.EmailSender.LastInvitationUrl.Should().NotBeNull();

        var guestClient = _factory.CreateClient();
        await AuthTestHelper.RegisterVerifyAndLoginAsync(guestClient, _factory, guestEmail, "Password123!", "Guest User");

        var invitationUri = new Uri(_factory.EmailSender.LastInvitationUrl!);
        var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(invitationUri.Query);
        var token = Uri.UnescapeDataString(query["token"].ToString());
        var acceptResponse = await guestClient.PostAsJsonAsync("/api/v1/invitations/accept", new { token });
        acceptResponse.EnsureSuccessStatusCode();

        using var uploadContent = new MultipartFormDataContent();
        uploadContent.Add(new ByteArrayContent(Encoding.UTF8.GetBytes("blocked")), "file", "blocked.txt");

        var uploadResponse = await guestClient.PostAsync($"/api/v1/spaces/{space.Id}/files", uploadContent);
        uploadResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private sealed record SpaceDetailResponse(Guid Id, string Name);

    private sealed record FolderResponse(Guid Id, string Name);

    private sealed record FileItemResponse(Guid Id, string Name, int CurrentVersion);

    private sealed record FileVersionResponse(int VersionNumber);

    private sealed record PagedFilesResponse(IReadOnlyList<FileItemResponse> Items, int Page, int PageSize, int TotalCount);
}
