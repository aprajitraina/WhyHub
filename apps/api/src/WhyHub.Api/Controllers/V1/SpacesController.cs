namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Spaces.Commands.CreateSpace;
using WhyHub.Application.Spaces.Commands.DeleteSpace;
using WhyHub.Application.Spaces.Commands.InviteSpaceMember;
using WhyHub.Application.Spaces.Commands.RemoveSpaceMember;
using WhyHub.Application.Spaces.Commands.TransferSpaceOwnership;
using WhyHub.Application.Spaces.Commands.UpdateSpace;
using WhyHub.Application.Spaces.Commands.UpdateSpaceMemberRole;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Spaces.Queries.GetSpaceById;
using WhyHub.Application.Spaces.Queries.ListMySpaces;
using WhyHub.Application.Spaces.Queries.ListSpaceInvitations;
using WhyHub.Application.Spaces.Queries.ListSpaceMembers;

/// <summary>
/// Space management endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/spaces")]
public sealed class SpacesController : ControllerBase
{
    private readonly ISender _sender;

    public SpacesController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SpaceSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SpaceSummaryDto>>> List(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListMySpacesQuery(), cancellationToken));

    [HttpPost]
    [ProducesResponseType(typeof(SpaceDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SpaceDetailDto>> Create(
        [FromBody] CreateSpaceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateSpaceCommand(request.Name, request.Description), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { spaceId = result.Id, version = "1.0" }, result);
    }

    [HttpGet("{spaceId:guid}")]
    [ProducesResponseType(typeof(SpaceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpaceDetailDto>> GetById(Guid spaceId, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetSpaceByIdQuery(spaceId), cancellationToken));

    [HttpPatch("{spaceId:guid}")]
    [ProducesResponseType(typeof(SpaceDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SpaceDetailDto>> Update(
        Guid spaceId,
        [FromBody] UpdateSpaceRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateSpaceCommand(spaceId, request.Name, request.Description), cancellationToken));

    [HttpDelete("{spaceId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid spaceId, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteSpaceCommand(spaceId), cancellationToken);
        return NoContent();
    }

    [HttpGet("{spaceId:guid}/members")]
    [ProducesResponseType(typeof(IReadOnlyList<SpaceMemberDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SpaceMemberDto>>> ListMembers(Guid spaceId, CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListSpaceMembersQuery(spaceId), cancellationToken));

    [HttpPost("{spaceId:guid}/invitations")]
    [ProducesResponseType(typeof(SpaceInvitationDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<SpaceInvitationDto>> Invite(
        Guid spaceId,
        [FromBody] InviteMemberRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new InviteSpaceMemberCommand(spaceId, request.Email, request.Role),
            cancellationToken);

        return Created(string.Empty, result);
    }

    [HttpGet("{spaceId:guid}/invitations")]
    [ProducesResponseType(typeof(IReadOnlyList<SpaceInvitationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SpaceInvitationDto>>> ListInvitations(
        Guid spaceId,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListSpaceInvitationsQuery(spaceId), cancellationToken));

    [HttpPatch("{spaceId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateMemberRole(
        Guid spaceId,
        Guid memberUserId,
        [FromBody] UpdateMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new UpdateSpaceMemberRoleCommand(spaceId, memberUserId, request.Role), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{spaceId:guid}/members/{memberUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveMember(Guid spaceId, Guid memberUserId, CancellationToken cancellationToken)
    {
        await _sender.Send(new RemoveSpaceMemberCommand(spaceId, memberUserId), cancellationToken);
        return NoContent();
    }

    [HttpPost("{spaceId:guid}/transfer-ownership")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> TransferOwnership(
        Guid spaceId,
        [FromBody] TransferOwnershipRequest request,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new TransferSpaceOwnershipCommand(spaceId, request.NewOwnerId), cancellationToken);
        return NoContent();
    }

    public sealed record CreateSpaceRequest(string Name, string? Description);

    public sealed record UpdateSpaceRequest(string Name, string? Description);

    public sealed record InviteMemberRequest(string Email, string Role);

    public sealed record UpdateMemberRoleRequest(string Role);

    public sealed record TransferOwnershipRequest(Guid NewOwnerId);
}
