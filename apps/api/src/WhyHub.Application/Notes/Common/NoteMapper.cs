namespace WhyHub.Application.Notes.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Domain.Notes;
using WhyHub.Domain.Users;

internal static class NoteMapper
{
    public static NoteSummaryDto ToSummaryDto(Note note, User author) =>
        new(
            note.Id,
            note.SpaceId,
            note.AuthorId,
            author.DisplayName,
            note.Title,
            note.CurrentVersion,
            note.CreatedAt,
            note.UpdatedAt);

    public static NoteDetailDto ToDetailDto(Note note, User author) =>
        new(
            note.Id,
            note.SpaceId,
            note.AuthorId,
            author.DisplayName,
            note.Title,
            note.ContentMarkdown,
            note.CurrentVersion,
            note.CreatedAt,
            note.UpdatedAt);

    public static NoteVersionDto ToVersionDto(NoteVersion version, User editor) =>
        new(
            version.Id,
            version.NoteId,
            version.VersionNumber,
            version.ContentMarkdown,
            version.EditedBy,
            editor.DisplayName,
            version.CreatedAt);
}

internal static class NoteGuard
{
    public static async Task<Note> GetActiveNoteAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid noteId,
        CancellationToken cancellationToken)
    {
        var note = await dbContext.Notes
            .FirstOrDefaultAsync(
                item => item.Id == noteId && item.SpaceId == spaceId && item.DeletedAt == null,
                cancellationToken);

        return note ?? throw new NotFoundAppException("Note was not found.");
    }
}
