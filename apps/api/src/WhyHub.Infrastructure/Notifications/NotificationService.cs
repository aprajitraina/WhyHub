namespace WhyHub.Infrastructure.Notifications;

using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Notifications;

public sealed class NotificationService : INotificationService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;

    public NotificationService(
        IApplicationDbContext dbContext,
        IEmailSender emailSender,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _emailSender = emailSender;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task NotifyAsync(
        Guid userId,
        string type,
        string title,
        string message,
        string? actionUrl,
        Guid? spaceId,
        string? resourceType,
        Guid? resourceId,
        bool sendEmail,
        CancellationToken cancellationToken = default)
    {
        var notification = Notification.Create(
            Guid.NewGuid(),
            userId,
            type,
            title,
            message,
            actionUrl,
            spaceId,
            resourceType,
            resourceId,
            _dateTimeProvider.UtcNow);

        _dbContext.Notifications.Add(notification);

        if (!sendEmail)
        {
            return;
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == userId && item.DeletedAt == null, cancellationToken);

        if (user is null)
        {
            return;
        }

        await _emailSender.SendNotificationAsync(user.Email, title, message, actionUrl, cancellationToken);
    }
}
