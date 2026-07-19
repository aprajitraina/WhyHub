namespace WhyHub.Application.Common.Interfaces;

public interface INotificationService
{
    Task NotifyAsync(
        Guid userId,
        string type,
        string title,
        string message,
        string? actionUrl,
        Guid? spaceId,
        string? resourceType,
        Guid? resourceId,
        bool sendEmail,
        CancellationToken cancellationToken = default);
}
