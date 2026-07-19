namespace WhyHub.Application.Spaces.Commands.TransferSpaceOwnership;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record TransferSpaceOwnershipCommand(Guid SpaceId, Guid NewOwnerId) : IRequest, ITransactionalRequest;

public sealed class TransferSpaceOwnershipCommandValidator : AbstractValidator<TransferSpaceOwnershipCommand>
{
    public TransferSpaceOwnershipCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.NewOwnerId).NotEmpty();
    }
}

internal sealed class TransferSpaceOwnershipCommandHandler : IRequestHandler<TransferSpaceOwnershipCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public TransferSpaceOwnershipCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task Handle(TransferSpaceOwnershipCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.SpaceOwnershipTransfer,
            cancellationToken);

        if (request.NewOwnerId == userId)
        {
            throw new ConflictAppException("You already own this space.");
        }

        var space = await SpaceGuard.GetSpaceAsync(_dbContext, request.SpaceId, cancellationToken);
        var currentOwner = await _dbContext.SpaceMembers
            .FirstOrDefaultAsync(
                member => member.SpaceId == request.SpaceId && member.UserId == userId,
                cancellationToken);

        var newOwner = await _dbContext.SpaceMembers
            .FirstOrDefaultAsync(
                member => member.SpaceId == request.SpaceId && member.UserId == request.NewOwnerId,
                cancellationToken);

        if (currentOwner is null || currentOwner.Role != SpaceRole.Owner)
        {
            throw new ForbiddenAppException("Only the current owner can transfer ownership.");
        }

        if (newOwner is null)
        {
            throw new NotFoundAppException("The selected user is not a member of this space.");
        }

        currentOwner.DemoteFromOwner(SpaceRole.Admin);
        newOwner.PromoteToOwner();
        space.TransferOwnership(request.NewOwnerId);
    }
}
