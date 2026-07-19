namespace WhyHub.Application.Files.Queries.ListFolders;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListFoldersQuery(Guid SpaceId, Guid? ParentFolderId = null) : IRequest<IReadOnlyList<FolderDto>>;

public sealed class ListFoldersQueryValidator : AbstractValidator<ListFoldersQuery>
{
    public ListFoldersQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class ListFoldersQueryHandler : IRequestHandler<ListFoldersQuery, IReadOnlyList<FolderDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListFoldersQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<FolderDto>> Handle(ListFoldersQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        if (request.ParentFolderId is not null)
        {
            await FileGuard.GetActiveFolderAsync(_dbContext, request.SpaceId, request.ParentFolderId.Value, cancellationToken);
        }

        var folders = await _dbContext.Folders
            .Where(folder => folder.SpaceId == request.SpaceId
                && folder.ParentFolderId == request.ParentFolderId
                && folder.DeletedAt == null)
            .OrderBy(folder => folder.Name)
            .ToListAsync(cancellationToken);

        return folders.Select(FileMapper.ToDto).ToList();
    }
}
