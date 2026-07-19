namespace WhyHub.Application.Users.Queries.GetCurrentUserProfile;

using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;

public sealed record GetCurrentUserProfileQuery : IRequest<UserProfileDto>;

internal sealed class GetCurrentUserProfileQueryHandler : IRequestHandler<GetCurrentUserProfileQuery, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IObjectStorage _objectStorage;

    public GetCurrentUserProfileQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IObjectStorage objectStorage)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _objectStorage = objectStorage;
    }

    public async Task<UserProfileDto> Handle(GetCurrentUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        return await UserProfileMapper.ToDtoAsync(user, _objectStorage, cancellationToken);
    }
}
