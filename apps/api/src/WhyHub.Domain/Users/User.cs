namespace WhyHub.Domain.Users;

using WhyHub.SharedKernel.Entities;
using WhyHub.SharedKernel.Guards;

/// <summary>
/// Application user account aggregate root.
/// </summary>
public sealed class User : AuditableEntity
{
    public const int MaxEmailLength = 256;
    public const int MaxDisplayNameLength = 100;
    public const int MaxBioLength = 2000;
    public const int MaxTimeZoneIdLength = 100;
    public const int MaxLocaleLength = 20;
    public const string DefaultTimeZoneId = "UTC";
    public const string DefaultLocale = "en-US";

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string? Bio { get; private set; }

    public string? AvatarObjectKey { get; private set; }

    public string TimeZoneId { get; private set; } = DefaultTimeZoneId;

    public string Locale { get; private set; } = DefaultLocale;

    public bool EmailVerified { get; private set; }

    private User()
    {
    }

    private User(Guid id, string email, string passwordHash, string displayName)
        : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        DisplayName = displayName;
    }

    public static User Create(Guid id, string email, string passwordHash, string displayName)
    {
        var normalizedEmail = Guard.AgainstNullOrWhiteSpace(email, nameof(email)).Trim().ToLowerInvariant();
        var hash = Guard.AgainstNullOrWhiteSpace(passwordHash, nameof(passwordHash));
        var name = Guard.AgainstNullOrWhiteSpace(displayName, nameof(displayName)).Trim();

        if (normalizedEmail.Length > MaxEmailLength)
        {
            throw new ArgumentException($"Email must not exceed {MaxEmailLength} characters.", nameof(email));
        }

        if (name.Length > MaxDisplayNameLength)
        {
            throw new ArgumentException($"Display name must not exceed {MaxDisplayNameLength} characters.", nameof(displayName));
        }

        return new User(id, normalizedEmail, hash, name);
    }

    public void UpdateProfile(string displayName, string? bio)
    {
        DisplayName = Guard.AgainstNullOrWhiteSpace(displayName, nameof(displayName)).Trim();

        if (DisplayName.Length > MaxDisplayNameLength)
        {
            throw new ArgumentException($"Display name must not exceed {MaxDisplayNameLength} characters.", nameof(displayName));
        }

        if (bio is not null && bio.Length > MaxBioLength)
        {
            throw new ArgumentException($"Bio must not exceed {MaxBioLength} characters.", nameof(bio));
        }

        Bio = bio;
    }

    public void MarkEmailVerified() => EmailVerified = true;

    public void UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = Guard.AgainstNullOrWhiteSpace(passwordHash, nameof(passwordHash));
    }

    public void UpdateSettings(string timeZoneId, string locale)
    {
        TimeZoneId = Guard.AgainstNullOrWhiteSpace(timeZoneId, nameof(timeZoneId)).Trim();

        if (TimeZoneId.Length > MaxTimeZoneIdLength)
        {
            throw new ArgumentException($"Time zone must not exceed {MaxTimeZoneIdLength} characters.", nameof(timeZoneId));
        }

        Locale = Guard.AgainstNullOrWhiteSpace(locale, nameof(locale)).Trim();

        if (Locale.Length > MaxLocaleLength)
        {
            throw new ArgumentException($"Locale must not exceed {MaxLocaleLength} characters.", nameof(locale));
        }
    }

    public void UpdateAvatar(string objectKey)
    {
        AvatarObjectKey = Guard.AgainstNullOrWhiteSpace(objectKey, nameof(objectKey)).Trim();
    }

    public void RemoveAvatar() => AvatarObjectKey = null;
}
