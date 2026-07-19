namespace WhyHub.Domain.Spaces;

using WhyHub.SharedKernel.Entities;

public sealed class SpaceMember : Entity
{
    public Guid SpaceId { get; private set; }

    public Guid UserId { get; private set; }

    public SpaceRole Role { get; private set; }

    public DateTimeOffset JoinedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    private SpaceMember()
    {
    }

    private SpaceMember(Guid id, Guid spaceId, Guid userId, SpaceRole role)
        : base(id)
    {
        SpaceId = spaceId;
        UserId = userId;
        Role = role;
        var utcNow = DateTimeOffset.UtcNow;
        JoinedAt = utcNow;
        UpdatedAt = utcNow;
    }

    public static SpaceMember Create(Guid id, Guid spaceId, Guid userId, SpaceRole role)
    {
        if (role == SpaceRole.Owner && userId == Guid.Empty)
        {
            throw new ArgumentException("Owner membership requires a valid user id.");
        }

        return new SpaceMember(id, spaceId, userId, role);
    }

    public void ChangeRole(SpaceRole role)
    {
        if (role == SpaceRole.Owner)
        {
            throw new InvalidOperationException("Use ownership transfer to assign the Owner role.");
        }

        Role = role;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void PromoteToOwner()
    {
        Role = SpaceRole.Owner;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void DemoteFromOwner(SpaceRole role)
    {
        if (role == SpaceRole.Owner)
        {
            throw new ArgumentException("Cannot demote to Owner.", nameof(role));
        }

        Role = role;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
