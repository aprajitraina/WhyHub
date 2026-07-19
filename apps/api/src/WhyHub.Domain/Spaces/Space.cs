namespace WhyHub.Domain.Spaces;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class Space : AuditableEntity
{
    public const int MaxNameLength = 100;
    public const int MaxSlugLength = 100;
    public const int MaxDescriptionLength = 2000;

    public Guid OwnerId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public string Slug { get; private set; } = string.Empty;

    private Space()
    {
    }

    private Space(Guid id, Guid ownerId, string name, string slug, string? description)
        : base(id)
    {
        OwnerId = ownerId;
        Name = name;
        Slug = slug;
        Description = description;
    }

    public static Space Create(Guid id, Guid ownerId, string name, string slug, string? description = null)
    {
        var normalizedName = Guard.AgainstNullOrWhiteSpace(name, nameof(name)).Trim();
        var normalizedSlug = Guard.AgainstNullOrWhiteSpace(slug, nameof(slug)).Trim().ToLowerInvariant();

        if (normalizedName.Length > MaxNameLength)
        {
            throw new ArgumentException($"Name must not exceed {MaxNameLength} characters.", nameof(name));
        }

        if (normalizedSlug.Length > MaxSlugLength)
        {
            throw new ArgumentException($"Slug must not exceed {MaxSlugLength} characters.", nameof(slug));
        }

        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Description must not exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        return new Space(id, ownerId, normalizedName, normalizedSlug, description);
    }

    public void Rename(string name, string slug)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name)).Trim();
        Slug = Guard.AgainstNullOrWhiteSpace(slug, nameof(slug)).Trim().ToLowerInvariant();

        if (Name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Name must not exceed {MaxNameLength} characters.", nameof(name));
        }

        if (Slug.Length > MaxSlugLength)
        {
            throw new ArgumentException($"Slug must not exceed {MaxSlugLength} characters.", nameof(slug));
        }
    }

    public void UpdateDescription(string? description)
    {
        if (description is not null && description.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Description must not exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        Description = description;
    }

    public void TransferOwnership(Guid newOwnerId)
    {
        if (newOwnerId == Guid.Empty)
        {
            throw new ArgumentException("New owner id is required.", nameof(newOwnerId));
        }

        OwnerId = newOwnerId;
    }
}
