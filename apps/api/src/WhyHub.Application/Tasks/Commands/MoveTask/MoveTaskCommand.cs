namespace WhyHub.Application.Tasks.Commands.MoveTask;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Tasks.Common;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

public sealed record MoveTaskCommand(Guid SpaceId, Guid TaskId, TaskStatus Status, int SortOrder)
    : IRequest<TaskDto>, ITransactionalRequest;

public sealed class MoveTaskCommandValidator : AbstractValidator<MoveTaskCommand>
{
    public MoveTaskCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}

internal sealed class MoveTaskCommandHandler : IRequestHandler<MoveTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public MoveTaskCommandHandler(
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

    public async Task<TaskDto> Handle(MoveTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var task = await TaskGuard.GetActiveTaskAsync(_dbContext, request.SpaceId, request.TaskId, cancellationToken);

        var canEdit = task.CreatedBy == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditAny);

        if (!canEdit)
        {
            throw new ForbiddenAppException("You do not have permission to move this task.");
        }

        task.Move(request.Status, request.SortOrder, _dateTimeProvider.UtcNow);

        var createdBy = await _dbContext.Users.FirstAsync(user => user.Id == task.CreatedBy, cancellationToken);
        User? assignee = null;

        if (task.AssigneeId is not null)
        {
            assignee = await _dbContext.Users.FirstAsync(user => user.Id == task.AssigneeId, cancellationToken);
        }

        return TaskMapper.ToDto(task, createdBy, assignee);
    }
}
