namespace WhyHub.Application.Files.Common;

using System.Security.Cryptography;
using WhyHub.Application.Files.Dtos;
using WhyHub.Domain.Files;
using WhyHub.Domain.Users;

internal static class FileMapper
{
    public static FolderDto ToDto(Folder folder) =>
        new(folder.Id, folder.SpaceId, folder.ParentFolderId, folder.Name, folder.CreatedAt);

    public static FileItemDto ToDto(FileItem file, User uploadedBy) =>
        new(
            file.Id,
            file.SpaceId,
            file.FolderId,
            file.UploadedBy,
            uploadedBy.DisplayName,
            file.Name,
            file.ContentType,
            file.SizeBytes,
            file.CurrentVersion,
            file.CreatedAt);

    public static FileVersionDto ToDto(FileVersion version, User uploadedBy) =>
        new(
            version.Id,
            version.FileItemId,
            version.VersionNumber,
            version.SizeBytes,
            version.UploadedBy,
            uploadedBy.DisplayName,
            version.CreatedAt);

    public static string ComputeHash(byte[] content)
    {
        var hash = SHA256.HashData(content);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
