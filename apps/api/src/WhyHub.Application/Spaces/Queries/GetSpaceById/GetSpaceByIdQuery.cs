namespace WhyHub.Application.Spaces.Queries.GetSpaceById;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record GetSpaceByIdQuery(Guid SpaceId) : IRequest<SpaceDetailDto>;

public sealed class GetSpaceByIdQueryValidator : AbstractValidator<GetSpaceByIdQuery>
{
    public GetSpaceByIdQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class GetSpaceByIdQueryHandler : IRequestHandler<GetSpaceByIdQuery, SpaceDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public GetSpaceByIdQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<SpaceDetailDto> Handle(GetSpaceByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(request.SpaceId, userId, SpacePermission.ContentRead, cancellationToken);

        var space = await SpaceGuard.GetSpaceAsync(_dbContext, request.SpaceId, cancellationToken);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken);

        return SpaceMapper.ToDetail(space, membership!.Role);
    }
}
