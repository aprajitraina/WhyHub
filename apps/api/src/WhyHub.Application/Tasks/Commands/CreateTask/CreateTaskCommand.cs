namespace WhyHub.Application.Tasks.Commands.CreateTask;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notifications.Common;
using WhyHub.Application.Tasks.Common;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

public sealed record CreateTaskCommand(
    Guid SpaceId,
    string Title,
    string? Description = null,
    TaskStatus Status = TaskStatus.Todo,
    TaskPriority Priority = TaskPriority.None,
    Guid? AssigneeId = null,
    DateOnly? DueDate = null) : IRequest<TaskDto>, ITransactionalRequest;

public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(TaskItem.MaxTitleLength);
        RuleFor(x => x.Description).MaximumLength(TaskItem.MaxDescriptionLength);
    }
}

internal sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly INotificationService _notificationService;
    private readonly AuthSettings _authSettings;

    public CreateTaskCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        INotificationService notificationService,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _notificationService = notificationService;
        _authSettings = authSettings.Value;
    }

    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        await TaskGuard.ValidateAssigneeAsync(_dbContext, request.SpaceId, request.AssigneeId, cancellationToken);

        var maxSortOrder = await _dbContext.Tasks
            .Where(task => task.SpaceId == request.SpaceId
                && task.Status == request.Status
                && task.DeletedAt == null)
            .Select(task => (int?)task.SortOrder)
            .MaxAsync(cancellationToken) ?? -1;

        var task = TaskItem.Create(
            Guid.NewGuid(),
            request.SpaceId,
            userId,
            request.Title,
            request.Description,
            request.Status,
            request.Priority,
            request.AssigneeId,
            request.DueDate,
            maxSortOrder + 1);

        _dbContext.Tasks.Add(task);

        var createdBy = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        User? assignee = null;

        if (request.AssigneeId is not null)
        {
            assignee = await _dbContext.Users.FirstAsync(user => user.Id == request.AssigneeId, cancellationToken);

            if (request.AssigneeId != userId)
            {
                var space = await _dbContext.Spaces.FirstAsync(item => item.Id == request.SpaceId, cancellationToken);
                var tasksUrl = $"{_authSettings.AppBaseUrl}/spaces/{request.SpaceId}/tasks";

                await _notificationService.NotifyAsync(
                    request.AssigneeId.Value,
                    NotificationTypes.TaskAssigned,
                    $"Task assigned: {task.Title}",
                    $"{createdBy.DisplayName} assigned you a task in {space.Name}.",
                    tasksUrl,
                    request.SpaceId,
                    "TaskItem",
                    task.Id,
                    sendEmail: true,
                    cancellationToken);
            }
        }

        return TaskMapper.ToDto(task, createdBy, assignee);
    }
}
