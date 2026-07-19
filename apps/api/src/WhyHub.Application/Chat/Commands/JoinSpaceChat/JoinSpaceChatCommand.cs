namespace WhyHub.Application.Chat.Commands.JoinSpaceChat;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record JoinSpaceChatCommand(Guid SpaceId) : IRequest;

public sealed class JoinSpaceChatCommandValidator : AbstractValidator<JoinSpaceChatCommand>
{
    public JoinSpaceChatCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class JoinSpaceChatCommandHandler : IRequestHandler<JoinSpaceChatCommand>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public JoinSpaceChatCommandHandler(
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task Handle(JoinSpaceChatCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.ContentRead,
            cancellationToken);
    }
}
