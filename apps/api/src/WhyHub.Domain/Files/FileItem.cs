namespace WhyHub.Domain.Files;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class FileItem : Entity
{
    public const int MaxNameLength = 255;

    public Guid SpaceId { get; private set; }

    public Guid? FolderId { get; private set; }

    public Guid UploadedBy { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeBytes { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string EncryptionKeyId { get; private set; } = string.Empty;

    public string ContentHash { get; private set; } = string.Empty;

    public int CurrentVersion { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    private FileItem()
    {
    }

    private FileItem(
        Guid id,
        Guid spaceId,
        Guid? folderId,
        Guid uploadedBy,
        string name,
        string contentType,
        long sizeBytes,
        string storageKey,
        string encryptionKeyId,
        string contentHash,
        int currentVersion)
        : base(id)
    {
        SpaceId = spaceId;
        FolderId = folderId;
        UploadedBy = uploadedBy;
        Name = name;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageKey = storageKey;
        EncryptionKeyId = encryptionKeyId;
        ContentHash = contentHash;
        CurrentVersion = currentVersion;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static FileItem Create(
        Guid id,
        Guid spaceId,
        Guid? folderId,
        Guid uploadedBy,
        string name,
        string contentType,
        long sizeBytes,
        string storageKey,
        string encryptionKeyId,
        string contentHash)
    {
        var normalizedName = Guard.AgainstNullOrWhiteSpace(name, nameof(name)).Trim();

        if (normalizedName.Length > MaxNameLength)
        {
            throw new ArgumentException($"File name must not exceed {MaxNameLength} characters.", nameof(name));
        }

        return new FileItem(
            id,
            spaceId,
            folderId,
            uploadedBy,
            normalizedName,
            Guard.AgainstNullOrWhiteSpace(contentType, nameof(contentType)),
            sizeBytes,
            Guard.AgainstNullOrWhiteSpace(storageKey, nameof(storageKey)),
            Guard.AgainstNullOrWhiteSpace(encryptionKeyId, nameof(encryptionKeyId)),
            Guard.AgainstNullOrWhiteSpace(contentHash, nameof(contentHash)),
            currentVersion: 1);
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public void ApplyVersion(
        int versionNumber,
        string storageKey,
        string contentHash,
        long sizeBytes,
        string contentType,
        Guid uploadedBy)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted files cannot be versioned.");
        }

        CurrentVersion = versionNumber;
        StorageKey = Guard.AgainstNullOrWhiteSpace(storageKey, nameof(storageKey));
        ContentHash = Guard.AgainstNullOrWhiteSpace(contentHash, nameof(contentHash));
        SizeBytes = sizeBytes;
        ContentType = Guard.AgainstNullOrWhiteSpace(contentType, nameof(contentType));
        UploadedBy = uploadedBy;
    }

    public void MarkDeleted(DateTimeOffset utcNow) => DeletedAt = utcNow;
}
