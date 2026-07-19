namespace WhyHub.Domain.Spaces;

public enum SpacePermission
{
    SpaceDelete,
    SpaceSettingsWrite,
    SpaceMembersInvite,
    SpaceMembersRemove,
    SpaceMembersRole,
    SpaceOwnershipTransfer,
    ContentCreate,
    ContentEditOwn,
    ContentEditAny,
    ContentDeleteOwn,
    ContentDeleteAny,
    ContentRead,
    AuditRead,
}
