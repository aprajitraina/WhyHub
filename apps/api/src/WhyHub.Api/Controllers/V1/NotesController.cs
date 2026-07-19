namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Notes.Commands.CreateNote;
using WhyHub.Application.Notes.Commands.DeleteNote;
using WhyHub.Application.Notes.Commands.UpdateNote;
using WhyHub.Application.Notes.Dtos;
using WhyHub.Application.Notes.Queries.GetNoteById;
using WhyHub.Application.Notes.Queries.ListNotes;
using WhyHub.Application.Notes.Queries.ListNoteVersions;

/// <summary>
/// Space note endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/notes")]
public sealed class NotesController : ControllerBase
{
    private readonly ISender _sender;

    public NotesController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<NoteSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<NoteSummaryDto>>> List(
        Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new ListNotesQuery(spaceId, page, pageSize), cancellationToken));

    [HttpGet("{noteId:guid}")]
    [ProducesResponseType(typeof(NoteDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NoteDetailDto>> GetById(
        Guid spaceId,
        Guid noteId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetNoteByIdQuery(spaceId, noteId), cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(NoteDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<NoteDetailDto>> Create(
        Guid spaceId,
        [FromBody] CreateNoteRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateNoteCommand(spaceId, request.Title, request.ContentMarkdown),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { spaceId, noteId = result.Id, version = "1.0" }, result);
    }

    [HttpPatch("{noteId:guid}")]
    [ProducesResponseType(typeof(NoteDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NoteDetailDto>> Update(
        Guid spaceId,
        Guid noteId,
        [FromBody] UpdateNoteRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(
            new UpdateNoteCommand(spaceId, noteId, request.Title, request.ContentMarkdown),
            cancellationToken));

    [HttpDelete("{noteId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid spaceId, Guid noteId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteNoteCommand(spaceId, noteId), cancellationToken);
        return NoContent();
    }

    [HttpGet("{noteId:guid}/versions")]
    [ProducesResponseType(typeof(IReadOnlyList<NoteVersionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<NoteVersionDto>>> ListVersions(
        Guid spaceId,
        Guid noteId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListNoteVersionsQuery(spaceId, noteId), cancellationToken));

    public sealed record CreateNoteRequest(string Title, string ContentMarkdown);

    public sealed record UpdateNoteRequest(string Title, string ContentMarkdown);
}
