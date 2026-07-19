namespace WhyHub.Application.Notes.Commands.UpdateNote;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Notes;
using WhyHub.Domain.Spaces;

public sealed record UpdateNoteCommand(Guid SpaceId, Guid NoteId, string Title, string ContentMarkdown)
    : IRequest<NoteDetailDto>, ITransactionalRequest;

public sealed class UpdateNoteCommandValidator : AbstractValidator<UpdateNoteCommand>
{
    public UpdateNoteCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.NoteId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(Note.MaxTitleLength);
        RuleFor(x => x.ContentMarkdown).MaximumLength(Note.MaxContentLength);
    }
}

internal sealed class UpdateNoteCommandHandler : IRequestHandler<UpdateNoteCommand, NoteDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateNoteCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<NoteDetailDto> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var note = await NoteGuard.GetActiveNoteAsync(_dbContext, request.SpaceId, request.NoteId, cancellationToken);

        var canEdit = note.AuthorId == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditAny);

        if (!canEdit)
        {
            throw new ForbiddenAppException("You do not have permission to edit this note.");
        }

        var utcNow = _dateTimeProvider.UtcNow;
        var contentChanged = note.Update(request.Title, request.ContentMarkdown, utcNow);

        if (contentChanged)
        {
            var version = NoteVersion.Create(
                Guid.NewGuid(),
                note.Id,
                note.CurrentVersion,
                note.ContentMarkdown,
                userId);

            _dbContext.NoteVersions.Add(version);
        }

        var author = await _dbContext.Users.FirstAsync(user => user.Id == note.AuthorId, cancellationToken);
        return NoteMapper.ToDetailDto(note, author);
    }
}
