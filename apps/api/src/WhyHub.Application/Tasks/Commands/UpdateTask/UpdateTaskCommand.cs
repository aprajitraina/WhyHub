namespace WhyHub.Application.Tasks.Commands.UpdateTask;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notifications.Common;
using WhyHub.Application.Tasks.Common;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

public sealed record UpdateTaskCommand(
    Guid SpaceId,
    Guid TaskId,
    string Title,
    string? Description,
    TaskStatus Status,
    TaskPriority Priority,
    Guid? AssigneeId,
    DateOnly? DueDate,
    int SortOrder) : IRequest<TaskDto>, ITransactionalRequest;

public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(TaskItem.MaxTitleLength);
        RuleFor(x => x.Description).MaximumLength(TaskItem.MaxDescriptionLength);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}

internal sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly INotificationService _notificationService;
    private readonly AuthSettings _authSettings;

    public UpdateTaskCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IDateTimeProvider dateTimeProvider,
        INotificationService notificationService,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _dateTimeProvider = dateTimeProvider;
        _notificationService = notificationService;
        _authSettings = authSettings.Value;
    }

    public async Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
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
            throw new ForbiddenAppException("You do not have permission to edit this task.");
        }

        await TaskGuard.ValidateAssigneeAsync(_dbContext, request.SpaceId, request.AssigneeId, cancellationToken);

        var previousAssigneeId = task.AssigneeId;
        var editor = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);

        task.Update(
            request.Title,
            request.Description,
            request.Status,
            request.Priority,
            request.AssigneeId,
            request.DueDate,
            request.SortOrder,
            _dateTimeProvider.UtcNow);

        if (request.AssigneeId is Guid newAssigneeId
            && newAssigneeId != previousAssigneeId
            && newAssigneeId != userId)
        {
            var space = await _dbContext.Spaces.FirstAsync(item => item.Id == request.SpaceId, cancellationToken);
            var tasksUrl = $"{_authSettings.AppBaseUrl}/spaces/{request.SpaceId}/tasks";

            await _notificationService.NotifyAsync(
                newAssigneeId,
                NotificationTypes.TaskAssigned,
                $"Task assigned: {task.Title}",
                $"{editor.DisplayName} assigned you a task in {space.Name}.",
                tasksUrl,
                request.SpaceId,
                "TaskItem",
                task.Id,
                sendEmail: true,
                cancellationToken);
        }

        var createdBy = await _dbContext.Users.FirstAsync(user => user.Id == task.CreatedBy, cancellationToken);
        User? assignee = null;

        if (task.AssigneeId is not null)
        {
            assignee = await _dbContext.Users.FirstAsync(user => user.Id == task.AssigneeId, cancellationToken);
        }

        return TaskMapper.ToDto(task, createdBy, assignee);
    }
}
