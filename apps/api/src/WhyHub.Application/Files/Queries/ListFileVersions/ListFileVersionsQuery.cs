namespace WhyHub.Application.Files.Queries.ListFileVersions;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListFileVersionsQuery(Guid SpaceId, Guid FileId) : IRequest<IReadOnlyList<FileVersionDto>>;

public sealed class ListFileVersionsQueryValidator : AbstractValidator<ListFileVersionsQuery>
{
    public ListFileVersionsQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FileId).NotEmpty();
    }
}

internal sealed class ListFileVersionsQueryHandler : IRequestHandler<ListFileVersionsQuery, IReadOnlyList<FileVersionDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListFileVersionsQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<FileVersionDto>> Handle(ListFileVersionsQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        await FileGuard.GetActiveFileAsync(_dbContext, request.SpaceId, request.FileId, cancellationToken);

        var rows = await (
            from version in _dbContext.FileVersions
                .Where(item => item.FileItemId == request.FileId)
                .OrderByDescending(item => item.VersionNumber)
            join user in _dbContext.Users on version.UploadedBy equals user.Id
            select new { version, user })
            .ToListAsync(cancellationToken);

        return rows.Select(row => FileMapper.ToDto(row.version, row.user)).ToList();
    }
}
