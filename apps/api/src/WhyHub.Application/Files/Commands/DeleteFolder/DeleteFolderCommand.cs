namespace WhyHub.Application.Files.Commands.DeleteFolder;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DeleteFolderCommand(Guid SpaceId, Guid FolderId) : IRequest, ITransactionalRequest;

public sealed class DeleteFolderCommandValidator : AbstractValidator<DeleteFolderCommand>
{
    public DeleteFolderCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FolderId).NotEmpty();
    }
}

internal sealed class DeleteFolderCommandHandler : IRequestHandler<DeleteFolderCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteFolderCommandHandler(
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

    public async Task Handle(DeleteFolderCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentDeleteOwn,
            cancellationToken);

        var folder = await FileGuard.GetActiveFolderAsync(_dbContext, request.SpaceId, request.FolderId, cancellationToken);

        var hasChildren = await _dbContext.Folders.AnyAsync(
            item => item.ParentFolderId == folder.Id && item.DeletedAt == null,
            cancellationToken);

        if (hasChildren)
        {
            throw new ConflictAppException("Folder is not empty.");
        }

        var hasFiles = await _dbContext.FileItems.AnyAsync(
            item => item.FolderId == folder.Id && item.DeletedAt == null,
            cancellationToken);

        if (hasFiles)
        {
            throw new ConflictAppException("Folder is not empty.");
        }

        folder.MarkDeleted(_dateTimeProvider.UtcNow);
    }
}
