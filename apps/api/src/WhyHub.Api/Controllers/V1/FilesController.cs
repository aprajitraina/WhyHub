namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Files.Commands.DeleteFile;
using WhyHub.Application.Files.Commands.UploadFile;
using WhyHub.Application.Files.Commands.UploadFileVersion;
using WhyHub.Application.Files.Dtos;
using WhyHub.Application.Files.Queries.DownloadFile;
using WhyHub.Application.Files.Queries.GetFileById;
using WhyHub.Application.Files.Queries.ListFileVersions;
using WhyHub.Application.Files.Queries.ListFiles;

/// <summary>
/// Space file endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/files")]
public sealed class FilesController : ControllerBase
{
    private readonly ISender _sender;

    public FilesController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<FileItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<FileItemDto>>> List(
        Guid spaceId,
        [FromQuery] Guid? folderId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new ListFilesQuery(spaceId, folderId, page, pageSize), cancellationToken));

    [HttpGet("{fileId:guid}")]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FileItemDto>> GetById(
        Guid spaceId,
        Guid fileId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetFileByIdQuery(spaceId, fileId), cancellationToken));

    [HttpPost]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FileItemDto>> Upload(
        Guid spaceId,
        IFormFile file,
        [FromQuery] Guid? folderId,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, cancellationToken);

        var result = await _sender.Send(
            new UploadFileCommand(
                spaceId,
                memory.ToArray(),
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                file.FileName,
                folderId),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { spaceId, fileId = result.Id, version = "1.0" }, result);
    }

    [HttpPost("{fileId:guid}/versions")]
    [RequestSizeLimit(104_857_600)]
    [ProducesResponseType(typeof(FileItemDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FileItemDto>> UploadVersion(
        Guid spaceId,
        Guid fileId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, cancellationToken);

        var result = await _sender.Send(
            new UploadFileVersionCommand(
                spaceId,
                fileId,
                memory.ToArray(),
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                file.FileName),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{fileId:guid}/download")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> Download(
        Guid spaceId,
        Guid fileId,
        [FromQuery] int? version,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DownloadFileQuery(spaceId, fileId, version), cancellationToken);
        return File(result.Content, result.ContentType, result.FileName);
    }

    [HttpGet("{fileId:guid}/versions")]
    [ProducesResponseType(typeof(IReadOnlyList<FileVersionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FileVersionDto>>> ListVersions(
        Guid spaceId,
        Guid fileId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListFileVersionsQuery(spaceId, fileId), cancellationToken));

    [HttpDelete("{fileId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid spaceId, Guid fileId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteFileCommand(spaceId, fileId), cancellationToken);
        return NoContent();
    }
}
