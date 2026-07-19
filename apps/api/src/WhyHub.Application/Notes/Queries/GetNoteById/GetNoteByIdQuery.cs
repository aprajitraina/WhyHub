namespace WhyHub.Application.Notes.Queries.GetNoteById;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notes.Common;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record GetNoteByIdQuery(Guid SpaceId, Guid NoteId) : IRequest<NoteDetailDto>;

public sealed class GetNoteByIdQueryValidator : AbstractValidator<GetNoteByIdQuery>
{
    public GetNoteByIdQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.NoteId).NotEmpty();
    }
}

internal sealed class GetNoteByIdQueryHandler : IRequestHandler<GetNoteByIdQuery, NoteDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public GetNoteByIdQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<NoteDetailDto> Handle(GetNoteByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var note = await NoteGuard.GetActiveNoteAsync(_dbContext, request.SpaceId, request.NoteId, cancellationToken);
        var author = await _dbContext.Users.FirstAsync(user => user.Id == note.AuthorId, cancellationToken);

        return NoteMapper.ToDetailDto(note, author);
    }
}
