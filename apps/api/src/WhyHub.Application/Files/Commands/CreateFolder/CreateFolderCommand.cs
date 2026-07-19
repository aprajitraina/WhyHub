namespace WhyHub.Application.Files.Commands.CreateFolder;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Files;
using WhyHub.Domain.Spaces;

public sealed record CreateFolderCommand(Guid SpaceId, string Name, Guid? ParentFolderId = null)
    : IRequest<FolderDto>, ITransactionalRequest;

public sealed class CreateFolderCommandValidator : AbstractValidator<CreateFolderCommand>
{
    public CreateFolderCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(Folder.MaxNameLength);
    }
}

internal sealed class CreateFolderCommandHandler : IRequestHandler<CreateFolderCommand, FolderDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public CreateFolderCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<FolderDto> Handle(CreateFolderCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        if (request.ParentFolderId is not null)
        {
            await FileGuard.GetActiveFolderAsync(_dbContext, request.SpaceId, request.ParentFolderId.Value, cancellationToken);
        }

        var duplicateExists = await _dbContext.Folders.AnyAsync(
            folder => folder.SpaceId == request.SpaceId
                && folder.ParentFolderId == request.ParentFolderId
                && folder.Name == request.Name.Trim()
                && folder.DeletedAt == null,
            cancellationToken);

        if (duplicateExists)
        {
            throw new ConflictAppException("A folder with this name already exists.");
        }

        var folder = Folder.Create(Guid.NewGuid(), request.SpaceId, request.Name, request.ParentFolderId);
        _dbContext.Folders.Add(folder);

        return FileMapper.ToDto(folder);
    }
}
