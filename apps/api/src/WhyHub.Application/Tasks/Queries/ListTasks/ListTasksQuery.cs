namespace WhyHub.Application.Tasks.Queries.ListTasks;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Tasks.Common;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

public sealed record ListTasksQuery(Guid SpaceId, string? Status = null) : IRequest<IReadOnlyList<TaskDto>>;

public sealed class ListTasksQueryValidator : AbstractValidator<ListTasksQuery>
{
    public ListTasksQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(status => string.IsNullOrWhiteSpace(status) || Enum.TryParse<TaskStatus>(status, true, out _))
            .WithMessage("Invalid task status filter.");
    }
}

internal sealed class ListTasksQueryHandler : IRequestHandler<ListTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListTasksQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var query = _dbContext.Tasks
            .Where(task => task.SpaceId == request.SpaceId && task.DeletedAt == null);

        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<TaskStatus>(request.Status, ignoreCase: true, out var status))
        {
            query = query.Where(task => task.Status == status);
        }

        var tasks = await query
            .OrderBy(task => task.Status)
            .ThenBy(task => task.SortOrder)
            .ToListAsync(cancellationToken);

        if (tasks.Count == 0)
        {
            return [];
        }

        var userIds = tasks
            .SelectMany(task => new[] { task.CreatedBy, task.AssigneeId })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Concat(tasks.Select(task => task.CreatedBy))
            .Distinct()
            .ToList();

        var users = await _dbContext.Users
            .Where(user => userIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);

        return tasks
            .Select(task =>
            {
                users.TryGetValue(task.CreatedBy, out var createdBy);
                User? assignee = null;

                if (task.AssigneeId is not null)
                {
                    users.TryGetValue(task.AssigneeId.Value, out assignee);
                }

                return TaskMapper.ToDto(task, createdBy!, assignee);
            })
            .ToList();
    }
}
