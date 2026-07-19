namespace WhyHub.Application.Notes.Dtos;

public sealed record NoteSummaryDto(
    Guid Id,
    Guid SpaceId,
    Guid AuthorId,
    string AuthorDisplayName,
    string Title,
    int CurrentVersion,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record NoteDetailDto(
    Guid Id,
    Guid SpaceId,
    Guid AuthorId,
    string AuthorDisplayName,
    string Title,
    string ContentMarkdown,
    int CurrentVersion,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record NoteVersionDto(
    Guid Id,
    Guid NoteId,
    int VersionNumber,
    string ContentMarkdown,
    Guid EditedBy,
    string EditedByDisplayName,
    DateTimeOffset CreatedAt);
