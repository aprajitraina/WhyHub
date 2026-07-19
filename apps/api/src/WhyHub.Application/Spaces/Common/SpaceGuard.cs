namespace WhyHub.Application.Spaces.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Spaces;

internal static class SpaceGuard
{
    public static async Task<Space> GetSpaceAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        CancellationToken cancellationToken)
    {
        var space = await dbContext.Spaces
            .FirstOrDefaultAsync(item => item.Id == spaceId, cancellationToken);

        if (space is null)
        {
            throw new NotFoundAppException("Space was not found.");
        }

        return space;
    }
}
