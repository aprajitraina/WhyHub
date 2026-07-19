namespace WhyHub.Application.Common.Interfaces;

using WhyHub.Application.Chat.Dtos;

public interface IChatNotifier
{
    Task MessageReceivedAsync(Guid spaceId, MessageDto message, CancellationToken cancellationToken = default);

    Task UserTypingAsync(
        Guid spaceId,
        Guid userId,
        string displayName,
        bool isTyping,
        CancellationToken cancellationToken = default);

    Task MessageReadAsync(Guid spaceId, MessageReadReceiptDto receipt, CancellationToken cancellationToken = default);
}
