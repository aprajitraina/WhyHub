namespace WhyHub.Application.Chat.Common;

using WhyHub.Application.Chat.Dtos;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Users;

internal static class MessageMapper
{
    public static MessageDto ToDto(Message message, User sender) =>
        new(
            message.Id,
            message.SpaceId,
            message.SenderId,
            sender.DisplayName,
            message.IsDeleted ? string.Empty : message.Content,
            message.AttachmentFileId,
            message.EditedAt,
            message.IsDeleted,
            message.CreatedAt);
}
