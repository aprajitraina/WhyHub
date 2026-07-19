namespace WhyHub.Application.Files.Common;

using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Files;

internal static class FileStorageService
{
    public static async Task<(FileItem File, FileVersion Version)> StoreNewFileAsync(
        IApplicationDbContext dbContext,
        IObjectStorage objectStorage,
        IFileEncryptionService encryptionService,
        Guid spaceId,
        Guid? folderId,
        Guid uploadedBy,
        string fileName,
        string contentType,
        byte[] content,
        CancellationToken cancellationToken)
    {
        var fileId = Guid.NewGuid();
        var encryptionKeyId = encryptionService.GetEncryptionKeyId(spaceId);
        var contentHash = FileMapper.ComputeHash(content);
        var encrypted = encryptionService.Encrypt(spaceId, content);
        var storageKey = FileStorageKeys.ForVersion(spaceId, fileId, versionNumber: 1);

        await using var encryptedStream = new MemoryStream(encrypted);
        await objectStorage.UploadAsync(storageKey, encryptedStream, "application/octet-stream", cancellationToken);

        var file = FileItem.Create(
            fileId,
            spaceId,
            folderId,
            uploadedBy,
            fileName,
            contentType,
            content.Length,
            storageKey,
            encryptionKeyId,
            contentHash);

        var version = FileVersion.Create(
            Guid.NewGuid(),
            file.Id,
            versionNumber: 1,
            storageKey,
            contentHash,
            content.Length,
            uploadedBy);

        dbContext.FileItems.Add(file);
        dbContext.FileVersions.Add(version);

        return (file, version);
    }

    public static async Task<FileVersion> StoreNewVersionAsync(
        IApplicationDbContext dbContext,
        IObjectStorage objectStorage,
        IFileEncryptionService encryptionService,
        FileItem file,
        Guid uploadedBy,
        string contentType,
        byte[] content,
        CancellationToken cancellationToken)
    {
        var versionNumber = file.CurrentVersion + 1;
        var contentHash = FileMapper.ComputeHash(content);
        var encrypted = encryptionService.Encrypt(file.SpaceId, content);
        var storageKey = FileStorageKeys.ForVersion(file.SpaceId, file.Id, versionNumber);

        await using var encryptedStream = new MemoryStream(encrypted);
        await objectStorage.UploadAsync(storageKey, encryptedStream, "application/octet-stream", cancellationToken);

        var version = FileVersion.Create(
            Guid.NewGuid(),
            file.Id,
            versionNumber,
            storageKey,
            contentHash,
            content.Length,
            uploadedBy);

        file.ApplyVersion(versionNumber, storageKey, contentHash, content.Length, contentType, uploadedBy);
        dbContext.FileVersions.Add(version);

        return version;
    }
}
