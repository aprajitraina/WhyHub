namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Files.Commands.CreateFolder;
using WhyHub.Application.Files.Commands.DeleteFolder;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Files.Queries.ListFolders;

/// <summary>
/// Space folder endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/folders")]
public sealed class FoldersController : ControllerBase
{
    private readonly ISender _sender;

    public FoldersController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FolderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FolderDto>>> List(
        Guid spaceId,
        [FromQuery] Guid? parentFolderId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListFoldersQuery(spaceId, parentFolderId), cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(FolderDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FolderDto>> Create(
        Guid spaceId,
        [FromBody] CreateFolderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateFolderCommand(spaceId, request.Name, request.ParentFolderId),
            cancellationToken);

        return CreatedAtAction(nameof(List), new { spaceId, version = "1.0" }, result);
    }

    [HttpDelete("{folderId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid spaceId, Guid folderId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFolderCommand(spaceId, folderId), cancellationToken);
        return NoContent();
    }

    public sealed record CreateFolderRequest(string Name, Guid? ParentFolderId = null);
}
