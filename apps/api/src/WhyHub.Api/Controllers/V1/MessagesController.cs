namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Chat.Commands.DeleteMessage;
using WhyHub.Application.Chat.Commands.EditMessage;
using WhyHub.Application.Chat.Commands.MarkMessageRead;
using WhyHub.Application.Chat.Commands.SendMessage;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Chat.Queries.ListMessages;
using WhyHub.Application.Common.Models;

/// <summary>
/// Space chat message endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/messages")]
public sealed class MessagesController : ControllerBase
{
    private readonly ISender _sender;

    public MessagesController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MessageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<MessageDto>>> List(
        Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new ListMessagesQuery(spaceId, page, pageSize), cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(MessageDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<MessageDto>> Send(
        Guid spaceId,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new SendMessageCommand(spaceId, request.Content, request.AttachmentFileId),
            cancellationToken);

        return CreatedAtAction(nameof(List), new { spaceId, version = "1.0" }, result);
    }

    [HttpPatch("{messageId:guid}")]
    [ProducesResponseType(typeof(MessageDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MessageDto>> Edit(
        Guid spaceId,
        Guid messageId,
        [FromBody] EditMessageRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new EditMessageCommand(spaceId, messageId, request.Content), cancellationToken));

    [HttpDelete("{messageId:guid}")]
    [ProducesResponseType(typeof(MessageDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MessageDto>> Delete(
        Guid spaceId,
        Guid messageId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new DeleteMessageCommand(spaceId, messageId), cancellationToken));

    [HttpPost("{messageId:guid}/read")]
    [ProducesResponseType(typeof(MessageReadReceiptDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MessageReadReceiptDto>> MarkRead(
        Guid spaceId,
        Guid messageId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new MarkMessageReadCommand(spaceId, messageId), cancellationToken));

    public sealed record SendMessageRequest(string Content, Guid? AttachmentFileId = null);

    public sealed record EditMessageRequest(string Content);
}
