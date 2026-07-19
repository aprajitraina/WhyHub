namespace WhyHub.Application.Users.Commands.UpdateUserProfile;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;
using WhyHub.Domain.Users;

public sealed record UpdateUserProfileCommand(string DisplayName, string? Bio) : IRequest<UserProfileDto>, ITransactionalRequest;

public sealed class UpdateUserProfileCommandValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileCommandValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(User.MaxDisplayNameLength);
        RuleFor(x => x.Bio).MaximumLength(User.MaxBioLength);
    }
}

internal sealed class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IObjectStorage _objectStorage;
    private readonly IUserActivityRecorder _activityRecorder;

    public UpdateUserProfileCommandHandler(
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

    public async Task<UserProfileDto> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        user.UpdateProfile(request.DisplayName, request.Bio);
        _activityRecorder.Record(user.Id, UserActivityTypes.ProfileUpdated, "Profile updated.");

        return await UserProfileMapper.ToDtoAsync(user, _objectStorage, cancellationToken);
    }
}
