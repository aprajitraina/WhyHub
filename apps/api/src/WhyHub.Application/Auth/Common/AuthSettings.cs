namespace WhyHub.Application.Auth.Common;

public sealed class AuthSettings
{
    public const string SectionName = "Auth";

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;

    public int EmailVerificationHours { get; set; } = 24;

    public int PasswordResetHours { get; set; } = 1;

    public string AppBaseUrl { get; set; } = "http://localhost:5173";
}
