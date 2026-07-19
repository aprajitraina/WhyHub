namespace WhyHub.Application.Users.Commands.UploadUserAvatar;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Application.Users.Dtos;

public sealed record UploadUserAvatarCommand(byte[] Content, string ContentType, string FileName)
    : IRequest<UserProfileDto>, ITransactionalRequest;

public sealed class UploadUserAvatarCommandValidator : AbstractValidator<UploadUserAvatarCommand>
{
    private static readonly HashSet<string> AllowedContentTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
    ];

    public UploadUserAvatarCommandValidator()
    {
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.Content.Length).LessThanOrEqualTo(5 * 1024 * 1024);
        RuleFor(x => x.ContentType).Must(type => AllowedContentTypes.Contains(type));
        RuleFor(x => x.FileName).NotEmpty();
    }
}

internal sealed class UploadUserAvatarCommandHandler : IRequestHandler<UploadUserAvatarCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IObjectStorage _objectStorage;
    private readonly IUserActivityRecorder _activityRecorder;

    public UploadUserAvatarCommandHandler(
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

    public async Task<UserProfileDto> Handle(UploadUserAvatarCommand request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        var extension = GetExtension(request.ContentType, request.FileName);
        var objectKey = $"avatars/{user.Id:N}/{Guid.NewGuid():N}.{extension}";

        if (!string.IsNullOrWhiteSpace(user.AvatarObjectKey))
        {
            await _objectStorage.DeleteAsync(user.AvatarObjectKey, cancellationToken);
        }

        await using var stream = new MemoryStream(request.Content);
        await _objectStorage.UploadAsync(objectKey, stream, request.ContentType, cancellationToken);

        user.UpdateAvatar(objectKey);
        _activityRecorder.Record(user.Id, UserActivityTypes.AvatarUploaded, "Avatar uploaded.");

        return await UserProfileMapper.ToDtoAsync(user, _objectStorage, cancellationToken);
    }

    private static string GetExtension(string contentType, string fileName)
    {
        var extension = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(extension))
        {
            return extension;
        }

        return contentType switch
        {
            "image/jpeg" => "jpg",
            "image/png" => "png",
            "image/webp" => "webp",
            _ => throw new ConflictAppException("Unsupported avatar file type."),
        };
    }
}
