namespace WhyHub.Application.Files.Common;

internal static class FileStorageKeys
{
    public static string ForVersion(Guid spaceId, Guid fileId, int versionNumber) =>
        $"spaces/{spaceId:N}/files/{fileId:N}/v{versionNumber}";
}
