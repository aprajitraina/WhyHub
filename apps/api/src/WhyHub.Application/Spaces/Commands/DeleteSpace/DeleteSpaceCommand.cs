namespace WhyHub.Application.Spaces.Commands.DeleteSpace;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DeleteSpaceCommand(Guid SpaceId) : IRequest, ITransactionalRequest;

public sealed class DeleteSpaceCommandValidator : AbstractValidator<DeleteSpaceCommand>
{
    public DeleteSpaceCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class DeleteSpaceCommandHandler : IRequestHandler<DeleteSpaceCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteSpaceCommandHandler(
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

    public async Task Handle(DeleteSpaceCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(request.SpaceId, userId, SpacePermission.SpaceDelete, cancellationToken);

        var space = await SpaceGuard.GetSpaceAsync(_dbContext, request.SpaceId, cancellationToken);
        space.MarkDeleted(_dateTimeProvider.UtcNow);
    }
}
