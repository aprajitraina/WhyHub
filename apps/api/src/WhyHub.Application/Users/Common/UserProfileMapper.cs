namespace WhyHub.Application.Users.Common;

using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Dtos;
using WhyHub.Domain.Users;

internal static class UserProfileMapper
{
    public static async Task<UserProfileDto> ToDtoAsync(
        User user,
        IObjectStorage objectStorage,
        CancellationToken cancellationToken)
    {
        string? avatarUrl = null;

        if (!string.IsNullOrWhiteSpace(user.AvatarObjectKey))
        {
            avatarUrl = await objectStorage.GetPresignedUrlAsync(
                user.AvatarObjectKey,
                TimeSpan.FromHours(1),
                cancellationToken);
        }

        return new UserProfileDto(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Bio,
            avatarUrl,
            user.TimeZoneId,
            user.Locale,
            user.EmailVerified,
            user.CreatedAt,
            user.UpdatedAt);
    }
}
