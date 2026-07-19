namespace WhyHub.Application.Spaces.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Spaces;

internal sealed class SpaceAuthorizationService : ISpaceAuthorizationService
{
    private readonly IApplicationDbContext _dbContext;

    public SpaceAuthorizationService(IApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<SpaceMembershipContext?> GetMembershipAsync(
        Guid spaceId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var member = await _dbContext.SpaceMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                membership => membership.SpaceId == spaceId && membership.UserId == userId,
                cancellationToken);

        return member is null ? null : new SpaceMembershipContext(spaceId, userId, member.Role);
    }

    public async Task RequirePermissionAsync(
        Guid spaceId,
        Guid userId,
        SpacePermission permission,
        CancellationToken cancellationToken = default)
    {
        var membership = await GetMembershipAsync(spaceId, userId, cancellationToken);

        if (membership is null)
        {
            throw new ForbiddenAppException("You are not a member of this space.");
        }

        if (!RolePermissions.HasPermission(membership.Role, permission))
        {
            throw new ForbiddenAppException("You do not have permission to perform this action.");
        }
    }
}
