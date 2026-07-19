namespace WhyHub.Domain.Auth;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class RefreshToken : Entity
{
    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public string? DeviceInfo { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private RefreshToken()
    {
    }

    private RefreshToken(Guid id, Guid userId, string tokenHash, DateTimeOffset expiresAt, string? deviceInfo)
        : base(id)
    {
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        DeviceInfo = deviceInfo;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static RefreshToken Create(Guid id, Guid userId, string tokenHash, DateTimeOffset expiresAt, string? deviceInfo)
    {
        Guard.AgainstNullOrWhiteSpace(tokenHash, nameof(tokenHash));
        return new RefreshToken(id, userId, tokenHash, expiresAt, deviceInfo);
    }

    public bool IsActive(DateTimeOffset utcNow) => RevokedAt is null && ExpiresAt > utcNow;

    public void Revoke(DateTimeOffset utcNow) => RevokedAt = utcNow;
}
