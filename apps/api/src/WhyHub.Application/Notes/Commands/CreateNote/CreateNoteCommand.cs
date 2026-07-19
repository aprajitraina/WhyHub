namespace WhyHub.Application.Notes.Commands.CreateNote;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Notes;
using WhyHub.Domain.Spaces;

public sealed record CreateNoteCommand(Guid SpaceId, string Title, string ContentMarkdown)
    : IRequest<NoteDetailDto>, ITransactionalRequest;

public sealed class CreateNoteCommandValidator : AbstractValidator<CreateNoteCommand>
{
    public CreateNoteCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Note.MaxTitleLength);
        RuleFor(x => x.ContentMarkdown).MaximumLength(Note.MaxContentLength);
    }
}

internal sealed class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, NoteDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public CreateNoteCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<NoteDetailDto> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        var author = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        var note = Note.Create(Guid.NewGuid(), request.SpaceId, userId, request.Title, request.ContentMarkdown);
        var version = NoteVersion.Create(Guid.NewGuid(), note.Id, note.CurrentVersion, note.ContentMarkdown, userId);

        _dbContext.Notes.Add(note);
        _dbContext.NoteVersions.Add(version);

        return NoteMapper.ToDetailDto(note, author);
    }
}
