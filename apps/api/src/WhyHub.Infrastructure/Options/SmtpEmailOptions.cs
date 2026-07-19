namespace WhyHub.Infrastructure.Options;

public sealed class SmtpEmailOptions
{
    public const string SectionName = "Email:Smtp";

    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 587;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FromAddress { get; set; } = "noreply@whyhub.local";

    public string FromName { get; set; } = "WhyHub";

    public bool UseSsl { get; set; } = true;
}
