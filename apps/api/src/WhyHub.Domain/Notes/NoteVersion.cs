namespace WhyHub.Domain.Notes;

using WhyHub.SharedKernel.Entities;

public sealed class NoteVersion : Entity
{
    public Guid NoteId { get; private set; }

    public int VersionNumber { get; private set; }

    public string ContentMarkdown { get; private set; } = string.Empty;

    public Guid EditedBy { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private NoteVersion()
    {
    }

    private NoteVersion(Guid id, Guid noteId, int versionNumber, string contentMarkdown, Guid editedBy)
        : base(id)
    {
        NoteId = noteId;
        VersionNumber = versionNumber;
        ContentMarkdown = contentMarkdown;
        EditedBy = editedBy;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static NoteVersion Create(Guid id, Guid noteId, int versionNumber, string contentMarkdown, Guid editedBy)
    {
        var normalized = contentMarkdown ?? string.Empty;

        if (normalized.Length > Note.MaxContentLength)
        {
            throw new ArgumentException($"Note content must not exceed {Note.MaxContentLength} characters.", nameof(contentMarkdown));
        }

        return new NoteVersion(id, noteId, versionNumber, normalized, editedBy);
    }
}
