namespace WhyHub.Application.Files.Commands.UploadFile;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record UploadFileCommand(
    Guid SpaceId,
    byte[] Content,
    string ContentType,
    string FileName,
    Guid? FolderId = null) : IRequest<FileItemDto>, ITransactionalRequest;

public sealed class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator(IOptions<FileSettings> options)
    {
        var maxSize = options.Value.MaxFileSizeBytes;

        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => (long)x.Content.Length).LessThanOrEqualTo(maxSize);
        RuleFor(x => x.ContentType).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty();
    }
}

internal sealed class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, FileItemDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IObjectStorage _objectStorage;
    private readonly IFileEncryptionService _encryptionService;
    private readonly IAuditRecorder _auditRecorder;

    public UploadFileCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IObjectStorage objectStorage,
        IFileEncryptionService encryptionService,
        IAuditRecorder auditRecorder)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _objectStorage = objectStorage;
        _encryptionService = encryptionService;
        _auditRecorder = auditRecorder;
    }

    public async Task<FileItemDto> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        await FileGuard.ValidateFolderReferenceAsync(_dbContext, request.SpaceId, request.FolderId, cancellationToken);

        var normalizedName = Path.GetFileName(request.FileName.Trim());
        var duplicateExists = await _dbContext.FileItems.AnyAsync(
            file => file.SpaceId == request.SpaceId
                && file.FolderId == request.FolderId
                && file.Name == normalizedName
                && file.DeletedAt == null,
            cancellationToken);

        if (duplicateExists)
        {
            throw new ConflictAppException("A file with this name already exists in the folder.");
        }

        var uploader = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        var (file, _) = await FileStorageService.StoreNewFileAsync(
            _dbContext,
            _objectStorage,
            _encryptionService,
            request.SpaceId,
            request.FolderId,
            userId,
            normalizedName,
            request.ContentType,
            request.Content,
            cancellationToken);

        _auditRecorder.Record(
            request.SpaceId,
            userId,
            AuditActions.FileUploaded,
            AuditResourceTypes.FileItem,
            file.Id,
            new
            {
                fileName = file.Name,
                contentHash = file.ContentHash,
                sizeBytes = file.SizeBytes,
                folderId = file.FolderId,
            });

        return FileMapper.ToDto(file, uploader);
    }
}
