namespace WhyHub.Application.Chat.Commands.MarkMessageRead;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Spaces;

public sealed record MarkMessageReadCommand(Guid SpaceId, Guid MessageId) : IRequest<MessageReadReceiptDto>, ITransactionalRequest;

public sealed class MarkMessageReadCommandValidator : AbstractValidator<MarkMessageReadCommand>
{
    public MarkMessageReadCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.MessageId).NotEmpty();
    }
}

internal sealed class MarkMessageReadCommandHandler : IRequestHandler<MarkMessageReadCommand, MessageReadReceiptDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IChatNotifier _chatNotifier;

    public MarkMessageReadCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IDateTimeProvider dateTimeProvider,
        IChatNotifier chatNotifier)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _dateTimeProvider = dateTimeProvider;
        _chatNotifier = chatNotifier;
    }

    public async Task<MessageReadReceiptDto> Handle(MarkMessageReadCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var messageExists = await _dbContext.Messages.AnyAsync(
            message => message.Id == request.MessageId && message.SpaceId == request.SpaceId,
            cancellationToken);

        if (!messageExists)
        {
            throw new NotFoundAppException("Message was not found.");
        }

        var existing = await _dbContext.MessageReadReceipts
            .FirstOrDefaultAsync(
                receipt => receipt.MessageId == request.MessageId && receipt.UserId == userId,
                cancellationToken);

        if (existing is not null)
        {
            return new MessageReadReceiptDto(existing.MessageId, existing.UserId, existing.ReadAt);
        }

        var utcNow = _dateTimeProvider.UtcNow;
        var receipt = MessageReadReceipt.Create(Guid.NewGuid(), request.MessageId, userId, utcNow);
        _dbContext.MessageReadReceipts.Add(receipt);

        var dto = new MessageReadReceiptDto(receipt.MessageId, receipt.UserId, receipt.ReadAt);
        await _chatNotifier.MessageReadAsync(request.SpaceId, dto, cancellationToken);

        return dto;
    }
}
