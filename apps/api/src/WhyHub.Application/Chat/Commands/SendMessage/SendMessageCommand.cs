namespace WhyHub.Application.Chat.Commands.SendMessage;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Chat.Common;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notifications.Common;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Spaces;

public sealed record SendMessageCommand(Guid SpaceId, string Content, Guid? AttachmentFileId = null)
    : IRequest<MessageDto>, ITransactionalRequest;

public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(Message.MaxContentLength);
    }
}

internal sealed class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, MessageDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IChatNotifier _chatNotifier;
    private readonly INotificationService _notificationService;
    private readonly AuthSettings _authSettings;

    public SendMessageCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IChatNotifier chatNotifier,
        INotificationService notificationService,
        IOptions<AuthSettings> authSettings)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _chatNotifier = chatNotifier;
        _notificationService = notificationService;
        _authSettings = authSettings.Value;
    }

    public async Task<MessageDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentCreate,
            cancellationToken);

        var sender = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);

        if (request.AttachmentFileId is { } attachmentFileId)
        {
            var attachmentExists = await _dbContext.FileItems.AnyAsync(
                file => file.Id == attachmentFileId
                    && file.SpaceId == request.SpaceId
                    && file.DeletedAt == null,
                cancellationToken);

            if (!attachmentExists)
            {
                throw new NotFoundAppException("Attachment file was not found in this space.");
            }
        }

        var message = Message.Create(
            Guid.NewGuid(),
            request.SpaceId,
            userId,
            request.Content,
            request.AttachmentFileId);

        _dbContext.Messages.Add(message);

        var dto = MessageMapper.ToDto(message, sender);
        await _chatNotifier.MessageReceivedAsync(request.SpaceId, dto, cancellationToken);

        var mentionedUsers = await MentionParser.ResolveMentionedUsersAsync(
            _dbContext,
            request.SpaceId,
            userId,
            request.Content,
            cancellationToken);

        var preview = request.Content.Length > 120 ? $"{request.Content[..120]}..." : request.Content;
        var chatUrl = $"{_authSettings.AppBaseUrl}/spaces/{request.SpaceId}/chat";

        foreach (var mentionedUser in mentionedUsers)
        {
            await _notificationService.NotifyAsync(
                mentionedUser.Id,
                NotificationTypes.ChatMention,
                $"{sender.DisplayName} mentioned you",
                preview,
                chatUrl,
                request.SpaceId,
                "Message",
                message.Id,
                sendEmail: true,
                cancellationToken);
        }

        return dto;
    }
}
