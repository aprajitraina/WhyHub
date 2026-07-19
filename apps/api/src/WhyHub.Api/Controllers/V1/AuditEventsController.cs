namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Audit.Dtos;
using WhyHub.Application.Audit.Queries.ListAuditEvents;
using WhyHub.Application.Audit.Queries.VerifyAuditEvent;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Explorer.Dtos;

/// <summary>
/// Space audit log endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces/{spaceId:guid}/audit-events")]
public sealed class AuditEventsController : ControllerBase
{
    private readonly ISender _sender;

    public AuditEventsController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AuditEventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AuditEventDto>>> List(
        Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new ListAuditEventsQuery(spaceId, page, pageSize), cancellationToken));

    [HttpPost("{auditEventId:guid}/verify")]
    [ProducesResponseType(typeof(BlockchainVerifyResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BlockchainVerifyResultDto>> Verify(
        Guid spaceId,
        Guid auditEventId,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new VerifyAuditEventQuery(spaceId, auditEventId), cancellationToken));
}
