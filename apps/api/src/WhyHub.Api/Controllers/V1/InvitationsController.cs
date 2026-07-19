namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Spaces.Commands.AcceptSpaceInvitation;
using WhyHub.Application.Spaces.Commands.DeclineSpaceInvitation;
using WhyHub.Application.Spaces.Dtos;

/// <summary>
/// Invitation acceptance endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/invitations")]
public sealed class InvitationsController : ControllerBase
{
    private readonly ISender _sender;

    public InvitationsController(ISender sender) => _sender = sender;

    [HttpPost("accept")]
    [ProducesResponseType(typeof(InvitationActionResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<InvitationActionResponse>> Accept(
        [FromBody] InvitationTokenRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new AcceptSpaceInvitationCommand(request.Token), cancellationToken));

    [HttpPost("decline")]
    [ProducesResponseType(typeof(InvitationActionResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<InvitationActionResponse>> Decline(
        [FromBody] InvitationTokenRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new DeclineSpaceInvitationCommand(request.Token), cancellationToken));

    public sealed record InvitationTokenRequest(string Token);
}
