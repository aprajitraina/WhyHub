namespace WhyHub.Application.Files.Queries.DownloadFile;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DownloadFileQuery(Guid SpaceId, Guid FileId, int? VersionNumber = null) : IRequest<FileDownloadDto>;

public sealed class DownloadFileQueryValidator : AbstractValidator<DownloadFileQuery>
{
    public DownloadFileQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FileId).NotEmpty();
        RuleFor(x => x.VersionNumber).GreaterThan(0).When(x => x.VersionNumber.HasValue);
    }
}

internal sealed class DownloadFileQueryHandler : IRequestHandler<DownloadFileQuery, FileDownloadDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IObjectStorage _objectStorage;
    private readonly IFileEncryptionService _encryptionService;

    public DownloadFileQueryHandler(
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

    public async Task<FileDownloadDto> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var file = await FileGuard.GetActiveFileAsync(_dbContext, request.SpaceId, request.FileId, cancellationToken);
        var versionNumber = request.VersionNumber ?? file.CurrentVersion;

        var version = await _dbContext.FileVersions
            .FirstOrDefaultAsync(
                item => item.FileItemId == file.Id && item.VersionNumber == versionNumber,
                cancellationToken)
            ?? throw new NotFoundAppException("File version was not found.");

        var stored = await _objectStorage.DownloadAsync(version.StorageKey, cancellationToken);
        await using (stored.Content)
        {
            using var encryptedMemory = new MemoryStream();
            await stored.Content.CopyToAsync(encryptedMemory, cancellationToken);
            var plaintext = _encryptionService.Decrypt(file.SpaceId, encryptedMemory.ToArray());

            return new FileDownloadDto(file.Name, file.ContentType, plaintext);
        }
    }
}
