namespace WhyHub.Application.Tasks.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Domain.Tasks;
using WhyHub.Domain.Users;

internal static class TaskMapper
{
    public static TaskDto ToDto(TaskItem task, User createdBy, User? assignee) =>
        new(
            task.Id,
            task.SpaceId,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.AssigneeId,
            assignee?.DisplayName,
            task.CreatedBy,
            createdBy.DisplayName,
            task.DueDate,
            task.SortOrder,
            task.CreatedAt,
            task.UpdatedAt);
}

internal static class TaskGuard
{
    public static async Task<TaskItem> GetActiveTaskAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid taskId,
        CancellationToken cancellationToken)
    {
        var task = await dbContext.Tasks
            .FirstOrDefaultAsync(
                item => item.Id == taskId && item.SpaceId == spaceId && item.DeletedAt == null,
                cancellationToken);

        return task ?? throw new NotFoundAppException("Task was not found.");
    }

    public static async Task ValidateAssigneeAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid? assigneeId,
        CancellationToken cancellationToken)
    {
        if (assigneeId is null)
        {
            return;
        }

        var isMember = await dbContext.SpaceMembers.AnyAsync(
            member => member.SpaceId == spaceId && member.UserId == assigneeId.Value,
            cancellationToken);

        if (!isMember)
        {
            throw new ConflictAppException("Assignee must be a member of this space.");
        }
    }
}
