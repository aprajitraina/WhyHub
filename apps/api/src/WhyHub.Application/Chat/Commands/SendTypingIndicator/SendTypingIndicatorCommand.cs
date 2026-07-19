namespace WhyHub.Application.Chat.Commands.SendTypingIndicator;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record SendTypingIndicatorCommand(Guid SpaceId, bool IsTyping) : IRequest;

public sealed class SendTypingIndicatorCommandValidator : AbstractValidator<SendTypingIndicatorCommand>
{
    public SendTypingIndicatorCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class SendTypingIndicatorCommandHandler : IRequestHandler<SendTypingIndicatorCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IChatNotifier _chatNotifier;

    public SendTypingIndicatorCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IChatNotifier chatNotifier)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _chatNotifier = chatNotifier;
    }

    public async Task Handle(SendTypingIndicatorCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);

        var displayName = await _dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.DisplayName)
            .FirstAsync(cancellationToken);

        await _chatNotifier.UserTypingAsync(request.SpaceId, userId, displayName, request.IsTyping, cancellationToken);
    }
}
