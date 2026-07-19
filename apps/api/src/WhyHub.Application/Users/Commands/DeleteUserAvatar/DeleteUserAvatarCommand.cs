namespace WhyHub.Application.Users.Commands.DeleteUserAvatar;

using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;

public sealed record DeleteUserAvatarCommand : IRequest<UserProfileDto>, ITransactionalRequest;

internal sealed class DeleteUserAvatarCommandHandler : IRequestHandler<DeleteUserAvatarCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IObjectStorage _objectStorage;
    private readonly IUserActivityRecorder _activityRecorder;

    public DeleteUserAvatarCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IObjectStorage objectStorage,
        IUserActivityRecorder activityRecorder)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _objectStorage = objectStorage;
        _activityRecorder = activityRecorder;
    }

    public async Task<UserProfileDto> Handle(DeleteUserAvatarCommand request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);

        if (!string.IsNullOrWhiteSpace(user.AvatarObjectKey))
        {
            await _objectStorage.DeleteAsync(user.AvatarObjectKey, cancellationToken);
            user.RemoveAvatar();
            _activityRecorder.Record(user.Id, UserActivityTypes.AvatarRemoved, "Avatar removed.");
        }

        return await UserProfileMapper.ToDtoAsync(user, _objectStorage, cancellationToken);
    }
}
