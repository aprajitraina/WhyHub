namespace WhyHub.Application.Files.Commands.DeleteFile;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Files.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DeleteFileCommand(Guid SpaceId, Guid FileId) : IRequest, ITransactionalRequest;

public sealed class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
{
    public DeleteFileCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.FileId).NotEmpty();
    }
}

internal sealed class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteFileCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(DeleteFileCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var file = await FileGuard.GetActiveFileAsync(_dbContext, request.SpaceId, request.FileId, cancellationToken);

        var canDelete = file.UploadedBy == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteAny);

        if (!canDelete)
        {
            throw new ForbiddenAppException("You do not have permission to delete this file.");
        }

        file.MarkDeleted(_dateTimeProvider.UtcNow);
    }
}
