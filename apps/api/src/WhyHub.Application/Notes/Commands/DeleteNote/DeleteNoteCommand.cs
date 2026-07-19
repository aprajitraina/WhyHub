namespace WhyHub.Application.Notes.Commands.DeleteNote;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DeleteNoteCommand(Guid SpaceId, Guid NoteId) : IRequest, ITransactionalRequest;

public sealed class DeleteNoteCommandValidator : AbstractValidator<DeleteNoteCommand>
{
    public DeleteNoteCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.NoteId).NotEmpty();
    }
}

internal sealed class DeleteNoteCommandHandler : IRequestHandler<DeleteNoteCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteNoteCommandHandler(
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

    public async Task Handle(DeleteNoteCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var note = await NoteGuard.GetActiveNoteAsync(_dbContext, request.SpaceId, request.NoteId, cancellationToken);

        var canDelete = note.AuthorId == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteAny);

        if (!canDelete)
        {
            throw new ForbiddenAppException("You do not have permission to delete this note.");
        }

        note.MarkDeleted(_dateTimeProvider.UtcNow);
    }
}
