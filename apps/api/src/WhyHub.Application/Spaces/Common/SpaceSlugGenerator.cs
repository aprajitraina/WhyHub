namespace WhyHub.Application.Spaces.Common;

using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Spaces;

internal static partial class SpaceSlugGenerator
{
    public static string CreateBaseSlug(string name)
    {
        var slug = name.Trim().ToLowerInvariant();
        slug = NonAlphanumericRegex().Replace(slug, "-");
        slug = slug.Trim('-');

        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = "space";
        }

        return slug.Length > Space.MaxSlugLength
            ? slug[..Space.MaxSlugLength].TrimEnd('-')
            : slug;
    }

    public static async Task<string> CreateUniqueSlugAsync(
        IApplicationDbContext dbContext,
        string name,
        Guid? excludeSpaceId = null,
        CancellationToken cancellationToken = default)
    {
        var baseSlug = CreateBaseSlug(name);
        var candidate = baseSlug;
        var suffix = 2;

        while (await SlugExistsAsync(dbContext, candidate, excludeSpaceId, cancellationToken))
        {
            var suffixText = $"-{suffix}";
            var maxBaseLength = Space.MaxSlugLength - suffixText.Length;
            var truncatedBase = baseSlug.Length > maxBaseLength ? baseSlug[..maxBaseLength].TrimEnd('-') : baseSlug;
            candidate = $"{truncatedBase}{suffixText}";
            suffix++;
        }

        return candidate;
    }

    private static Task<bool> SlugExistsAsync(
        IApplicationDbContext dbContext,
        string slug,
        Guid? excludeSpaceId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Spaces.Where(space => space.Slug == slug);

        if (excludeSpaceId.HasValue)
        {
            query = query.Where(space => space.Id != excludeSpaceId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    [GeneratedRegex(@"[^a-z0-9]+", RegexOptions.Compiled)]
    private static partial Regex NonAlphanumericRegex();
}
