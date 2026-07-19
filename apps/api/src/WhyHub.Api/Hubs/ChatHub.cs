namespace WhyHub.Api.Hubs;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WhyHub.Application.Chat.Commands.JoinSpaceChat;
using WhyHub.Application.Chat.Commands.MarkMessageRead;
using WhyHub.Application.Chat.Commands.SendMessage;
using WhyHub.Application.Chat.Commands.SendTypingIndicator;
using WhyHub.Application.Chat.Common;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Interfaces;

/// <summary>
/// Real-time chat hub for space-scoped messaging.
/// </summary>
[Authorize]
public sealed class ChatHub : Hub
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;

    public ChatHub(ISender sender, ICurrentUserService currentUserService)
    {
        _sender = sender;
        _currentUserService = currentUserService;
    }

    public async Task JoinSpace(Guid spaceId)
    {
        await _sender.Send(new JoinSpaceChatCommand(spaceId));
        await Groups.AddToGroupAsync(Context.ConnectionId, ChatGroupNames.ForSpace(spaceId));

        if (_currentUserService.UserId is { } userId)
        {
            await Clients.OthersInGroup(ChatGroupNames.ForSpace(spaceId)).SendAsync("UserJoined", userId);
        }
    }

    public async Task LeaveSpace(Guid spaceId)
    {
        var userId = _currentUserService.UserId;
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, ChatGroupNames.ForSpace(spaceId));

        if (userId is not null)
        {
            await Clients.OthersInGroup(ChatGroupNames.ForSpace(spaceId)).SendAsync("UserLeft", userId);
        }
    }

    public Task<MessageDto> SendMessage(Guid spaceId, string content) =>
        _sender.Send(new SendMessageCommand(spaceId, content));

    public Task Typing(Guid spaceId, bool isTyping) =>
        _sender.Send(new SendTypingIndicatorCommand(spaceId, isTyping));

    public Task<MessageReadReceiptDto> MarkRead(Guid spaceId, Guid messageId) =>
        _sender.Send(new MarkMessageReadCommand(spaceId, messageId));
}
