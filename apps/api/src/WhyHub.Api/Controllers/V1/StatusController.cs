namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WhyHub.Application.Health.Queries.GetHealthStatus;

/// <summary>
/// Application status and metadata endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/status")]
[EnableRateLimiting("fixed")]
public sealed class StatusController : ControllerBase
{
    private readonly ISender _sender;

    public StatusController(ISender sender) => _sender = sender;

    /// <summary>
    /// Returns service metadata for clients and operators.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthStatusDto>> GetStatus(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetHealthStatusQuery(), cancellationToken);
        return Ok(result);
    }
}
