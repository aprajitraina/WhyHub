namespace WhyHub.Application.Notifications.Common;

using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Users;

public static partial class MentionParser
{
    [GeneratedRegex(@"@([A-Za-z0-9._+-]+)", RegexOptions.Compiled)]
    private static partial Regex MentionTokenRegex();

    public static IReadOnlyList<string> ExtractMentionTokens(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return [];
        }

        return MentionTokenRegex()
            .Matches(content)
            .Select(match => match.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static async Task<IReadOnlyList<User>> ResolveMentionedUsersAsync(
        IApplicationDbContext dbContext,
        Guid spaceId,
        Guid senderId,
        string content,
        CancellationToken cancellationToken)
    {
        var tokens = ExtractMentionTokens(content);
        if (tokens.Count == 0)
        {
            return [];
        }

        var members = await (
            from member in dbContext.SpaceMembers
            join user in dbContext.Users on member.UserId equals user.Id
            where member.SpaceId == spaceId && user.DeletedAt == null && user.Id != senderId
            select user)
            .ToListAsync(cancellationToken);

        return members
            .Where(user => tokens.Any(token => MatchesMention(token, user)))
            .ToList();
    }

    private static bool MatchesMention(string token, User user)
    {
        if (string.Equals(token, user.DisplayName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var compactDisplayName = user.DisplayName.Replace(" ", string.Empty, StringComparison.Ordinal);
        if (string.Equals(token, compactDisplayName, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var emailLocalPart = user.Email.Split('@')[0];
        return string.Equals(token, emailLocalPart, StringComparison.OrdinalIgnoreCase);
    }
}
