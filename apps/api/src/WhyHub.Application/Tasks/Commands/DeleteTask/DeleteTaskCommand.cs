namespace WhyHub.Application.Tasks.Commands.DeleteTask;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Tasks.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record DeleteTaskCommand(Guid SpaceId, Guid TaskId) : IRequest, ITransactionalRequest;

public sealed class DeleteTaskCommandValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.TaskId).NotEmpty();
    }
}

internal sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeleteTaskCommandHandler(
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

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var task = await TaskGuard.GetActiveTaskAsync(_dbContext, request.SpaceId, request.TaskId, cancellationToken);

        var canDelete = task.CreatedBy == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentDeleteAny);

        if (!canDelete)
        {
            throw new ForbiddenAppException("You do not have permission to delete this task.");
        }

        task.MarkDeleted(_dateTimeProvider.UtcNow);
    }
}
