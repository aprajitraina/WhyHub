namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Tasks.Commands.CreateTask;
using WhyHub.Application.Tasks.Commands.DeleteTask;
using WhyHub.Application.Tasks.Commands.MoveTask;
using WhyHub.Application.Tasks.Commands.UpdateTask;
using WhyHub.Application.Tasks.Dtos;
using WhyHub.Application.Tasks.Queries.ListTasks;

/// <summary>
/// Space task board endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/tasks")]
public sealed class TasksController : ControllerBase
{
    private readonly ISender _sender;

    public TasksController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> List(
        Guid spaceId,
        [FromQuery] string? status,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListTasksQuery(spaceId, status), cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<TaskDto>> Create(
        Guid spaceId,
        [FromBody] CreateTaskRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateTaskCommand(
                spaceId,
                request.Title,
                request.Description,
                request.Status,
                request.Priority,
                request.AssigneeId,
                request.DueDate),
            cancellationToken);

        return Created(string.Empty, result);
    }

    [HttpPatch("{taskId:guid}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskDto>> Update(
        Guid spaceId,
        Guid taskId,
        [FromBody] UpdateTaskRequestDto request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(
            new UpdateTaskCommand(
                spaceId,
                taskId,
                request.Title,
                request.Description,
                request.Status,
                request.Priority,
                request.AssigneeId,
                request.DueDate,
                request.SortOrder),
            cancellationToken));

    [HttpPost("{taskId:guid}/move")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TaskDto>> Move(
        Guid spaceId,
        Guid taskId,
        [FromBody] MoveTaskRequestDto request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new MoveTaskCommand(spaceId, taskId, request.Status, request.SortOrder), cancellationToken));

    [HttpDelete("{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid spaceId, Guid taskId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTaskCommand(spaceId, taskId), cancellationToken);
        return NoContent();
    }
}
