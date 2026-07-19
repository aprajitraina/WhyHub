namespace WhyHub.Application.Chat.Commands.EditMessage;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Chat.Common;
using WhyHub.Application.Chat.Dtos;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Chat;
using WhyHub.Domain.Spaces;

public sealed record EditMessageCommand(Guid SpaceId, Guid MessageId, string Content)
    : IRequest<MessageDto>, ITransactionalRequest;

public sealed class EditMessageCommandValidator : AbstractValidator<EditMessageCommand>
{
    public EditMessageCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.MessageId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(Message.MaxContentLength);
    }
}

internal sealed class EditMessageCommandHandler : IRequestHandler<EditMessageCommand, MessageDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IChatNotifier _chatNotifier;

    public EditMessageCommandHandler(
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

    public async Task<MessageDto> Handle(EditMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken)
            ?? throw new ForbiddenAppException("You are not a member of this space.");

        var message = await _dbContext.Messages
            .FirstOrDefaultAsync(item => item.Id == request.MessageId && item.SpaceId == request.SpaceId, cancellationToken)
            ?? throw new NotFoundAppException("Message was not found.");

        var canEdit = message.SenderId == userId
            ? RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditOwn)
            : RolePermissions.HasPermission(membership.Role, SpacePermission.ContentEditAny);

        if (!canEdit)
        {
            throw new ForbiddenAppException("You do not have permission to edit this message.");
        }

        message.Edit(request.Content, _dateTimeProvider.UtcNow);

        var sender = await _dbContext.Users.FirstAsync(user => user.Id == message.SenderId, cancellationToken);
        var dto = MessageMapper.ToDto(message, sender);
        await _chatNotifier.MessageReceivedAsync(request.SpaceId, dto, cancellationToken);

        return dto;
    }
}
