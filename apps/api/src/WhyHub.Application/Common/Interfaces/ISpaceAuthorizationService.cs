namespace WhyHub.Application.Common.Interfaces;

using WhyHub.Domain.Spaces;

public sealed record SpaceMembershipContext(
    Guid SpaceId,
    Guid UserId,
    SpaceRole Role);

public interface ISpaceAuthorizationService
{
    Task<SpaceMembershipContext?> GetMembershipAsync(Guid spaceId, Guid userId, CancellationToken cancellationToken = default);

    Task RequirePermissionAsync(Guid spaceId, Guid userId, SpacePermission permission, CancellationToken cancellationToken = default);
}
