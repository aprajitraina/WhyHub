namespace WhyHub.Domain.Spaces;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class SpaceInvitation : Entity
{
    public Guid SpaceId { get; private set; }

    public Guid InvitedByUserId { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public SpaceRole Role { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public InvitationStatus Status { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private SpaceInvitation()
    {
    }

    private SpaceInvitation(
        Guid id,
        Guid spaceId,
        Guid invitedByUserId,
        string email,
        SpaceRole role,
        string tokenHash,
        DateTimeOffset expiresAt)
        : base(id)
    {
        SpaceId = spaceId;
        InvitedByUserId = invitedByUserId;
        Email = email;
        Role = role;
        TokenHash = tokenHash;
        Status = InvitationStatus.Pending;
        ExpiresAt = expiresAt;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static SpaceInvitation Create(
        Guid id,
        Guid spaceId,
        Guid invitedByUserId,
        string email,
        SpaceRole role,
        string tokenHash,
        DateTimeOffset expiresAt)
    {
        if (role == SpaceRole.Owner)
        {
            throw new ArgumentException("Invitations cannot assign the Owner role.", nameof(role));
        }

        var normalizedEmail = Guard.AgainstNullOrWhiteSpace(email, nameof(email)).Trim().ToLowerInvariant();
        Guard.AgainstNullOrWhiteSpace(tokenHash, nameof(tokenHash));

        return new SpaceInvitation(id, spaceId, invitedByUserId, normalizedEmail, role, tokenHash, expiresAt);
    }

    public bool IsPending(DateTimeOffset utcNow) =>
        Status == InvitationStatus.Pending && ExpiresAt > utcNow;

    public void Accept()
    {
        if (Status != InvitationStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invitations can be accepted.");
        }

        Status = InvitationStatus.Accepted;
    }

    public void Decline()
    {
        if (Status != InvitationStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invitations can be declined.");
        }

        Status = InvitationStatus.Declined;
    }

    public void Cancel()
    {
        if (Status != InvitationStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invitations can be cancelled.");
        }

        Status = InvitationStatus.Cancelled;
    }

    public void MarkExpired()
    {
        if (Status == InvitationStatus.Pending)
        {
            Status = InvitationStatus.Expired;
        }
    }
}
