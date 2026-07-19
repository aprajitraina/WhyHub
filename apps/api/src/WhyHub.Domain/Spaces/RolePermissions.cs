namespace WhyHub.Domain.Spaces;

public static class RolePermissions
{
    private static readonly HashSet<SpacePermission> OwnerPermissions =
    [
        SpacePermission.SpaceDelete,
        SpacePermission.SpaceSettingsWrite,
        SpacePermission.SpaceMembersInvite,
        SpacePermission.SpaceMembersRemove,
        SpacePermission.SpaceMembersRole,
        SpacePermission.SpaceOwnershipTransfer,
        SpacePermission.ContentCreate,
        SpacePermission.ContentEditOwn,
        SpacePermission.ContentEditAny,
        SpacePermission.ContentDeleteOwn,
        SpacePermission.ContentDeleteAny,
        SpacePermission.ContentRead,
        SpacePermission.AuditRead,
    ];

    private static readonly HashSet<SpacePermission> AdminPermissions =
    [
        SpacePermission.SpaceSettingsWrite,
        SpacePermission.SpaceMembersInvite,
        SpacePermission.SpaceMembersRemove,
        SpacePermission.ContentCreate,
        SpacePermission.ContentEditOwn,
        SpacePermission.ContentEditAny,
        SpacePermission.ContentDeleteOwn,
        SpacePermission.ContentDeleteAny,
        SpacePermission.ContentRead,
        SpacePermission.AuditRead,
    ];

    private static readonly HashSet<SpacePermission> MemberPermissions =
    [
        SpacePermission.ContentCreate,
        SpacePermission.ContentEditOwn,
        SpacePermission.ContentDeleteOwn,
        SpacePermission.ContentRead,
    ];

    private static readonly HashSet<SpacePermission> GuestPermissions =
    [
        SpacePermission.ContentRead,
    ];

    public static IReadOnlySet<SpacePermission> For(SpaceRole role) => role switch
    {
        SpaceRole.Owner => OwnerPermissions,
        SpaceRole.Admin => AdminPermissions,
        SpaceRole.Member => MemberPermissions,
        SpaceRole.Guest => GuestPermissions,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown space role."),
    };

    public static bool HasPermission(SpaceRole role, SpacePermission permission) => For(role).Contains(permission);
}
