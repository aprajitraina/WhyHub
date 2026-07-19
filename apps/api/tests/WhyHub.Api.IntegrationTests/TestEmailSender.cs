namespace WhyHub.Api.IntegrationTests;

using WhyHub.Application.Common.Interfaces;

public sealed class TestEmailSender : IEmailSender
{
    public string? LastVerificationUrl { get; private set; }

    public string? LastPasswordResetUrl { get; private set; }

    public string? LastInvitationUrl { get; private set; }

    public Task SendEmailVerificationAsync(string email, string verificationUrl, CancellationToken cancellationToken = default)
    {
        LastVerificationUrl = verificationUrl;
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default)
    {
        LastPasswordResetUrl = resetUrl;
        return Task.CompletedTask;
    }

    public Task SendSpaceInvitationAsync(string email, string invitationUrl, string spaceName, CancellationToken cancellationToken = default)
    {
        LastInvitationUrl = invitationUrl;
        return Task.CompletedTask;
    }

    public Task SendNotificationAsync(
        string email,
        string subject,
        string message,
        string? actionUrl,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
