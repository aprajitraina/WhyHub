namespace WhyHub.Api.Controllers.V1;

using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Users.Commands.DeleteUserAvatar;
using WhyHub.Application.Users.Commands.RevokeOtherUserSessions;
using WhyHub.Application.Users.Commands.RevokeUserSession;
using WhyHub.Application.Users.Commands.UpdateUserProfile;
using WhyHub.Application.Users.Commands.UpdateUserSettings;
using WhyHub.Application.Users.Commands.UploadUserAvatar;
using WhyHub.Application.Users.Dtos;
using WhyHub.Application.Users.Queries.GetCurrentUserProfile;
using WhyHub.Application.Users.Queries.ListUserActivity;
using WhyHub.Application.Users.Queries.ListUserSessions;

/// <summary>
/// Current-user profile, settings, avatar, sessions, and activity endpoints.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/users/me")]
public sealed class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender) => _sender = sender;

    /// <summary>Returns the authenticated user's profile.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> GetProfile(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new GetCurrentUserProfileQuery(), cancellationToken));

    /// <summary>Updates display name and bio.</summary>
    [HttpPut("profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateUserProfileCommand(request.DisplayName, request.Bio), cancellationToken));

    /// <summary>Updates timezone and locale preferences.</summary>
    [HttpPut("settings")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> UpdateSettings(
        [FromBody] UpdateSettingsRequest request,
        CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new UpdateUserSettingsCommand(request.TimeZoneId, request.Locale), cancellationToken));

    /// <summary>Uploads or replaces the user's avatar.</summary>
    [HttpPost("avatar")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> UploadAvatar(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest("Avatar file is required.");
        }

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, cancellationToken);

        var command = new UploadUserAvatarCommand(
            memory.ToArray(),
            file.ContentType,
            file.FileName);

        return Ok(await _sender.Send(command, cancellationToken));
    }

    /// <summary>Removes the user's avatar.</summary>
    [HttpDelete("avatar")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserProfileDto>> DeleteAvatar(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new DeleteUserAvatarCommand(), cancellationToken));

    /// <summary>Lists active sessions for the authenticated user.</summary>
    [HttpGet("sessions")]
    [ProducesResponseType(typeof(IReadOnlyList<UserSessionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<UserSessionDto>>> ListSessions(CancellationToken cancellationToken) =>
        Ok(await _sender.Send(new ListUserSessionsQuery(), cancellationToken));

    /// <summary>Revokes a specific session.</summary>
    [HttpDelete("sessions/{sessionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeSession(Guid sessionId, CancellationToken cancellationToken)
    {
        await _sender.Send(new RevokeUserSessionCommand(sessionId), cancellationToken);
        return NoContent();
    }

    /// <summary>Revokes all sessions except the current one.</summary>
    [HttpPost("sessions/revoke-others")]
    [ProducesResponseType(typeof(RevokeOtherSessionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RevokeOtherSessionsResponse>> RevokeOtherSessions(CancellationToken cancellationToken)
    {
        var revokedCount = await _sender.Send(new RevokeOtherUserSessionsCommand(), cancellationToken);
        return Ok(new RevokeOtherSessionsResponse(revokedCount));
    }

    /// <summary>Returns a paginated activity feed for the authenticated user.</summary>
    [HttpGet("activity")]
    [ProducesResponseType(typeof(PagedResult<UserActivityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<UserActivityDto>>> ListActivity(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        Ok(await _sender.Send(new ListUserActivityQuery(page, pageSize), cancellationToken));

    public sealed record UpdateProfileRequest(string DisplayName, string? Bio);

    public sealed record UpdateSettingsRequest(string TimeZoneId, string Locale);

    public sealed record RevokeOtherSessionsResponse(int RevokedCount);
}
