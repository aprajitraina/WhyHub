namespace WhyHub.Application.Users.Commands.UpdateUserSettings;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;
using WhyHub.Domain.Users;

public sealed record UpdateUserSettingsCommand(string TimeZoneId, string Locale) : IRequest<UserProfileDto>, ITransactionalRequest;

public sealed class UpdateUserSettingsCommandValidator : AbstractValidator<UpdateUserSettingsCommand>
{
    public UpdateUserSettingsCommandValidator()
    {
        RuleFor(x => x.TimeZoneId).NotEmpty().MaximumLength(User.MaxTimeZoneIdLength);
        RuleFor(x => x.Locale).NotEmpty().MaximumLength(User.MaxLocaleLength);
    }
}

internal sealed class UpdateUserSettingsCommandHandler : IRequestHandler<UpdateUserSettingsCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IObjectStorage _objectStorage;
    private readonly IUserActivityRecorder _activityRecorder;

    public UpdateUserSettingsCommandHandler(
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

    public async Task<UserProfileDto> Handle(UpdateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        user.UpdateSettings(request.TimeZoneId, request.Locale);
        _activityRecorder.Record(user.Id, UserActivityTypes.SettingsUpdated, "Account settings updated.");

        return await UserProfileMapper.ToDtoAsync(user, _objectStorage, cancellationToken);
    }
}
