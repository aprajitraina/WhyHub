namespace WhyHub.Domain.UnitTests.Spaces;

using FluentAssertions;
using WhyHub.Domain.Spaces;

public sealed class RolePermissionsTests
{
    [Theory]
    [InlineData(SpaceRole.Owner, SpacePermission.SpaceDelete, true)]
    [InlineData(SpaceRole.Admin, SpacePermission.SpaceDelete, false)]
    [InlineData(SpaceRole.Member, SpacePermission.ContentCreate, true)]
    [InlineData(SpaceRole.Guest, SpacePermission.ContentCreate, false)]
    [InlineData(SpaceRole.Guest, SpacePermission.ContentRead, true)]
    [InlineData(SpaceRole.Admin, SpacePermission.SpaceMembersInvite, true)]
    [InlineData(SpaceRole.Member, SpacePermission.SpaceMembersInvite, false)]
    public void HasPermission_ShouldMatchRoleMatrix(SpaceRole role, SpacePermission permission, bool expected) =>
        RolePermissions.HasPermission(role, permission).Should().Be(expected);
}
