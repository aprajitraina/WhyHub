namespace WhyHub.Domain.Files;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class Folder : Entity
{
    public const int MaxNameLength = 200;

    public Guid SpaceId { get; private set; }

    public Guid? ParentFolderId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    private Folder()
    {
    }

    private Folder(Guid id, Guid spaceId, Guid? parentFolderId, string name)
        : base(id)
    {
        SpaceId = spaceId;
        ParentFolderId = parentFolderId;
        Name = name;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static Folder Create(Guid id, Guid spaceId, string name, Guid? parentFolderId = null)
    {
        var normalizedName = Guard.AgainstNullOrWhiteSpace(name, nameof(name)).Trim();

        if (normalizedName.Length > MaxNameLength)
        {
            throw new ArgumentException($"Folder name must not exceed {MaxNameLength} characters.", nameof(name));
        }

        return new Folder(id, spaceId, parentFolderId, normalizedName);
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public void Rename(string name)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted folders cannot be renamed.");
        }

        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name)).Trim();

        if (Name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Folder name must not exceed {MaxNameLength} characters.", nameof(name));
        }
    }

    public void MarkDeleted(DateTimeOffset utcNow) => DeletedAt = utcNow;
}
