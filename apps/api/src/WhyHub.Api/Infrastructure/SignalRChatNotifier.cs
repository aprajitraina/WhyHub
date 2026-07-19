namespace WhyHub.Api.Infrastructure;

using Microsoft.AspNetCore.SignalR;
using WhyHub.Api.Hubs;
using WhyHub.Application.Chat.Common;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Interfaces;

public sealed class SignalRChatNotifier : IChatNotifier
{
    private readonly IHubContext<ChatHub> _hubContext;

    public SignalRChatNotifier(IHubContext<ChatHub> hubContext) => _hubContext = hubContext;

    public Task MessageReceivedAsync(Guid spaceId, MessageDto message, CancellationToken cancellationToken = default) =>
        _hubContext.Clients
            .Group(ChatGroupNames.ForSpace(spaceId))
            .SendAsync("ReceiveMessage", message, cancellationToken);

    public Task UserTypingAsync(
        Guid spaceId,
        Guid userId,
        string displayName,
        bool isTyping,
        CancellationToken cancellationToken = default) =>
        _hubContext.Clients
            .Group(ChatGroupNames.ForSpace(spaceId))
            .SendAsync("UserTyping", new { userId, displayName, isTyping }, cancellationToken);

    public Task MessageReadAsync(Guid spaceId, MessageReadReceiptDto receipt, CancellationToken cancellationToken = default) =>
        _hubContext.Clients
            .Group(ChatGroupNames.ForSpace(spaceId))
            .SendAsync("MessageRead", receipt, cancellationToken);
}
