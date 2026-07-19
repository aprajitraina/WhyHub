namespace WhyHub.Application.Spaces.Common;

using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Domain.Spaces;

internal static class SpaceMapper
{
    public static SpaceSummaryDto ToSummary(Space space, SpaceRole role) =>
        new(space.Id, space.Name, space.Slug, space.Description, role, space.CreatedAt, space.UpdatedAt);

    public static SpaceDetailDto ToDetail(Space space, SpaceRole role) =>
        new(space.Id, space.OwnerId, space.Name, space.Slug, space.Description, role, space.CreatedAt, space.UpdatedAt);
}
