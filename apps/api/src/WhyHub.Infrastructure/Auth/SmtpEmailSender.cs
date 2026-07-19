namespace WhyHub.Infrastructure.Auth;

using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Infrastructure.Options;

public sealed partial class SmtpEmailSender : IEmailSender
{
    private readonly SmtpEmailOptions _options;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(IOptions<SmtpEmailOptions> options, ILogger<SmtpEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task SendEmailVerificationAsync(string email, string verificationUrl, CancellationToken cancellationToken = default) =>
        SendAsync(
            email,
            "Verify your WhyHub email",
            $"Please verify your email address: {verificationUrl}",
            verificationUrl,
            cancellationToken);

    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default) =>
        SendAsync(
            email,
            "Reset your WhyHub password",
            $"Reset your password using this link: {resetUrl}",
            resetUrl,
            cancellationToken);

    public Task SendSpaceInvitationAsync(
        string email,
        string invitationUrl,
        string spaceName,
        CancellationToken cancellationToken = default) =>
        SendAsync(
            email,
            $"Invitation to join {spaceName} on WhyHub",
            $"You have been invited to join {spaceName}. Accept the invitation: {invitationUrl}",
            invitationUrl,
            cancellationToken);

    public Task SendNotificationAsync(
        string email,
        string subject,
        string message,
        string? actionUrl,
        CancellationToken cancellationToken = default) =>
        SendAsync(email, subject, message, actionUrl, cancellationToken);

    private async Task SendAsync(
        string email,
        string subject,
        string body,
        string? actionUrl,
        CancellationToken cancellationToken)
    {
        using var mailMessage = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName),
            Subject = subject,
            Body = actionUrl is null ? body : $"{body}\n\n{actionUrl}",
            IsBodyHtml = false,
        };

        mailMessage.To.Add(email);

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.UseSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
        };

        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            client.Credentials = new NetworkCredential(_options.Username, _options.Password);
        }

        await client.SendMailAsync(mailMessage, cancellationToken);
        LogEmailSent(_logger, email, subject);
    }

    [LoggerMessage(EventId = 3010, Level = LogLevel.Information, Message = "SMTP email sent to {Email}: {Subject}")]
    private static partial void LogEmailSent(ILogger logger, string email, string subject);
}
