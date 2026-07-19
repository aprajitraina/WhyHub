namespace WhyHub.Domain.Auth;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

public sealed class UserSecurityToken : Entity
{
    public Guid UserId { get; private set; }

    public TokenType Type { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; private set; }

    public DateTimeOffset? ConsumedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private UserSecurityToken()
    {
    }

    private UserSecurityToken(Guid id, Guid userId, TokenType type, string tokenHash, DateTimeOffset expiresAt)
        : base(id)
    {
        UserId = userId;
        Type = type;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public static UserSecurityToken Create(Guid id, Guid userId, TokenType type, string tokenHash, DateTimeOffset expiresAt)
    {
        Guard.AgainstNullOrWhiteSpace(tokenHash, nameof(tokenHash));
        return new UserSecurityToken(id, userId, type, tokenHash, expiresAt);
    }

    public bool IsValid(DateTimeOffset utcNow) => ConsumedAt is null && ExpiresAt > utcNow;

    public void Consume(DateTimeOffset utcNow) => ConsumedAt = utcNow;
}
