namespace WhyHub.Application.Files.Queries.GetFileById;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record GetFileByIdQuery(Guid SpaceId, Guid FileId) : IRequest<FileItemDto>;

public sealed class GetFileByIdQueryValidator : AbstractValidator<GetFileByIdQuery>
{
    public GetFileByIdQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FileId).NotEmpty();
    }
}

internal sealed class GetFileByIdQueryHandler : IRequestHandler<GetFileByIdQuery, FileItemDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public GetFileByIdQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<FileItemDto> Handle(GetFileByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var file = await FileGuard.GetActiveFileAsync(_dbContext, request.SpaceId, request.FileId, cancellationToken);
        var uploader = await _dbContext.Users.FirstAsync(user => user.Id == file.UploadedBy, cancellationToken);

        return FileMapper.ToDto(file, uploader);
    }
}
