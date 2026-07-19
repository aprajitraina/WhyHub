namespace WhyHub.Application.Common.Interfaces;

public interface IEmailSender
{
    Task SendEmailVerificationAsync(string email, string verificationUrl, CancellationToken cancellationToken = default);

    Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default);

    Task SendSpaceInvitationAsync(string email, string invitationUrl, string spaceName, CancellationToken cancellationToken = default);

    Task SendNotificationAsync(
        string email,
        string subject,
        string message,
        string? actionUrl,
        CancellationToken cancellationToken = default);
}
