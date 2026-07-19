namespace WhyHub.Application.Users.Common;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Users;

internal static class CurrentUserGuard
{
    public static Guid RequireUserId(ICurrentUserService currentUserService)
    {
        if (currentUserService.UserId is not { } userId)
        {
            throw new UnauthorizedAppException("Authentication is required.");
        }

        return userId;
    }

    public static async Task<User> GetCurrentUserAsync(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        var userId = RequireUserId(currentUserService);

        var user = await dbContext.Users
            .FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);

        if (user is null)
        {
            throw new NotFoundAppException("User account was not found.");
        }

        return user;
    }
}
