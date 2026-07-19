namespace WhyHub.Application.Chat.Dtos;

public sealed record MessageDto(
    Guid Id,
    Guid SpaceId,
    Guid SenderId,
    string SenderDisplayName,
    string Content,
    Guid? AttachmentFileId,
    DateTimeOffset? EditedAt,
    bool IsDeleted,
    DateTimeOffset CreatedAt);

public sealed record MessageReadReceiptDto(
    Guid MessageId,
    Guid UserId,
    DateTimeOffset ReadAt);
