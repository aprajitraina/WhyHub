namespace WhyHub.Application.Files.Commands.UploadFileVersion;

using FluentValidation;
using MediatR;
using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record UploadFileVersionCommand(
    Guid SpaceId,
    Guid FileId,
    byte[] Content,
    string ContentType,
    string FileName) : IRequest<FileItemDto>, ITransactionalRequest;

public sealed class UploadFileVersionCommandValidator : AbstractValidator<UploadFileVersionCommand>
{
    public UploadFileVersionCommandValidator(IOptions<FileSettings> options)
    {
        var maxSize = options.Value.MaxFileSizeBytes;

        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FileId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => (long)x.Content.Length).LessThanOrEqualTo(maxSize);
        RuleFor(x => x.ContentType).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty();
    }
}

internal sealed class UploadFileVersionCommandHandler : IRequestHandler<UploadFileVersionCommand, FileItemDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IObjectStorage _objectStorage;
    private readonly IFileEncryptionService _encryptionService;

    public UploadFileVersionCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IObjectStorage objectStorage,
        IFileEncryptionService encryptionService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _objectStorage = objectStorage;
        _encryptionService = encryptionService;
    }

    public async Task<FileItemDto> Handle(UploadFileVersionCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        var file = await FileGuard.GetActiveFileAsync(_dbContext, request.SpaceId, request.FileId, cancellationToken);
        var uploader = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);

        await FileStorageService.StoreNewVersionAsync(
            _dbContext,
            _objectStorage,
            _encryptionService,
            file,
            userId,
            request.ContentType,
            request.Content,
            cancellationToken);

        return FileMapper.ToDto(file, uploader);
    }
}
