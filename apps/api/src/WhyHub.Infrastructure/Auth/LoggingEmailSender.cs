namespace WhyHub.Infrastructure.Auth;

using Microsoft.Extensions.Logging;
using WhyHub.Application.Common.Interfaces;

internal static partial class EmailLogs
{
    [LoggerMessage(EventId = 3000, Level = LogLevel.Information, Message = "Email verification for {Email}: {VerificationUrl}")]
    public static partial void VerificationEmail(ILogger logger, string email, string verificationUrl);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Password reset for {Email}: {ResetUrl}")]
    public static partial void PasswordResetEmail(ILogger logger, string email, string resetUrl);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Information, Message = "Space invitation for {Email} to {SpaceName}: {InvitationUrl}")]
    public static partial void SpaceInvitationEmail(ILogger logger, string email, string spaceName, string invitationUrl);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Information, Message = "Notification email for {Email}: {Subject} {ActionUrl}")]
    public static partial void NotificationEmail(ILogger logger, string email, string subject, string? actionUrl);
}

public sealed class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger) => _logger = logger;

    public Task SendEmailVerificationAsync(string email, string verificationUrl, CancellationToken cancellationToken = default)
    {
        EmailLogs.VerificationEmail(_logger, email, verificationUrl);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken = default)
    {
        EmailLogs.PasswordResetEmail(_logger, email, resetUrl);
        return Task.CompletedTask;
    }

    public Task SendSpaceInvitationAsync(string email, string invitationUrl, string spaceName, CancellationToken cancellationToken = default)
    {
        EmailLogs.SpaceInvitationEmail(_logger, email, spaceName, invitationUrl);
        return Task.CompletedTask;
    }

    public Task SendNotificationAsync(
        string email,
        string subject,
        string message,
        string? actionUrl,
        CancellationToken cancellationToken = default)
    {
        EmailLogs.NotificationEmail(_logger, email, subject, actionUrl);
        return Task.CompletedTask;
    }
}
