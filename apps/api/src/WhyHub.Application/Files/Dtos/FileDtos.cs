namespace WhyHub.Application.Files.Dtos;

public sealed record FolderDto(
    Guid Id,
    Guid SpaceId,
    Guid? ParentFolderId,
    string Name,
    DateTimeOffset CreatedAt);

public sealed record FileItemDto(
    Guid Id,
    Guid SpaceId,
    Guid? FolderId,
    Guid UploadedBy,
    string UploadedByDisplayName,
    string Name,
    string ContentType,
    long SizeBytes,
    int CurrentVersion,
    DateTimeOffset CreatedAt);

public sealed record FileVersionDto(
    Guid Id,
    Guid FileItemId,
    int VersionNumber,
    long SizeBytes,
    Guid UploadedBy,
    string UploadedByDisplayName,
    DateTimeOffset CreatedAt);

public sealed record FileDownloadDto(
    string FileName,
    string ContentType,
    byte[] Content);
