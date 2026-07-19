namespace WhyHub.Domain.Files;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class FileVersion : Entity
{
    public Guid FileItemId { get; private set; }

    public int VersionNumber { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string ContentHash { get; private set; } = string.Empty;

    public long SizeBytes { get; private set; }

    public Guid UploadedBy { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private FileVersion()
    {
    }

    private FileVersion(
        Guid id,
        Guid fileItemId,
        int versionNumber,
        string storageKey,
        string contentHash,
        long sizeBytes,
        Guid uploadedBy)
        : base(id)
    {
        FileItemId = fileItemId;
        VersionNumber = versionNumber;
        StorageKey = storageKey;
        ContentHash = contentHash;
        SizeBytes = sizeBytes;
        UploadedBy = uploadedBy;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static FileVersion Create(
        Guid id,
        Guid fileItemId,
        int versionNumber,
        string storageKey,
        string contentHash,
        long sizeBytes,
        Guid uploadedBy) =>
        new(
            id,
            fileItemId,
            versionNumber,
            Guard.AgainstNullOrWhiteSpace(storageKey, nameof(storageKey)),
            Guard.AgainstNullOrWhiteSpace(contentHash, nameof(contentHash)),
            sizeBytes,
            uploadedBy);
}
