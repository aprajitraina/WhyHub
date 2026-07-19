namespace WhyHub.Domain.Notes;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class Note : Entity
{
    public const int MaxTitleLength = 200;

    public const int MaxContentLength = 100_000;

    public Guid SpaceId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string ContentMarkdown { get; private set; } = string.Empty;

    public int CurrentVersion { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    private Note()
    {
    }

    private Note(Guid id, Guid spaceId, Guid authorId, string title, string contentMarkdown)
        : base(id)
    {
        SpaceId = spaceId;
        AuthorId = authorId;
        Title = title;
        ContentMarkdown = contentMarkdown;
        CurrentVersion = 1;
        var utcNow = DateTimeOffset.UtcNow;
        CreatedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public static Note Create(Guid id, Guid spaceId, Guid authorId, string title, string contentMarkdown)
    {
        var normalizedTitle = Guard.AgainstNullOrWhiteSpace(title, nameof(title)).Trim();

        if (normalizedTitle.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Note title must not exceed {MaxTitleLength} characters.", nameof(title));
        }

        var normalizedContent = NormalizeContent(contentMarkdown);

        return new Note(id, spaceId, authorId, normalizedTitle, normalizedContent);
    }

    public bool IsDeleted => DeletedAt.HasValue;

    public bool Update(string title, string contentMarkdown, DateTimeOffset utcNow)
    {
        if (IsDeleted)
        {
            throw new InvalidOperationException("Deleted notes cannot be edited.");
        }

        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title)).Trim();

        if (Title.Length > MaxTitleLength)
        {
            throw new ArgumentException($"Note title must not exceed {MaxTitleLength} characters.", nameof(title));
        }

        var normalizedContent = NormalizeContent(contentMarkdown);
        var contentChanged = !string.Equals(ContentMarkdown, normalizedContent, StringComparison.Ordinal);
        ContentMarkdown = normalizedContent;
        UpdatedAt = utcNow;

        if (contentChanged)
        {
            CurrentVersion++;
        }

        return contentChanged;
    }

    public void MarkDeleted(DateTimeOffset utcNow)
    {
        DeletedAt = utcNow;
        UpdatedAt = utcNow;
    }

    private static string NormalizeContent(string contentMarkdown)
    {
        var normalized = contentMarkdown ?? string.Empty;

        if (normalized.Length > MaxContentLength)
        {
            throw new ArgumentException($"Note content must not exceed {MaxContentLength} characters.", nameof(contentMarkdown));
        }

        return normalized;
    }
}
