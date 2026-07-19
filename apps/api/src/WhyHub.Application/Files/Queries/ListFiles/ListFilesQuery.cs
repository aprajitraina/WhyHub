namespace WhyHub.Application.Files.Queries.ListFiles;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListFilesQuery(Guid SpaceId, Guid? FolderId = null, int Page = 1, int PageSize = 50)
    : IRequest<PagedResult<FileItemDto>>;

public sealed class ListFilesQueryValidator : AbstractValidator<ListFilesQuery>
{
    public ListFilesQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, PagedResult<FileItemDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListFilesQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<PagedResult<FileItemDto>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        await FileGuard.ValidateFolderReferenceAsync(_dbContext, request.SpaceId, request.FolderId, cancellationToken);

        var query = _dbContext.FileItems
            .Where(file => file.SpaceId == request.SpaceId
                && file.FolderId == request.FolderId
                && file.DeletedAt == null)
            .OrderByDescending(file => file.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);

        var rows = await (
            from file in query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
            join user in _dbContext.Users on file.UploadedBy equals user.Id
            select new { file, user })
            .ToListAsync(cancellationToken);

        var items = rows.Select(row => FileMapper.ToDto(row.file, row.user)).ToList();
        return new PagedResult<FileItemDto>(items, request.Page, request.PageSize, totalCount);
    }
}
