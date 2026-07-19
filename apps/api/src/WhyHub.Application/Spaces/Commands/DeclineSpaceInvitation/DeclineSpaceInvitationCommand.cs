namespace WhyHub.Application.Spaces.Commands.DeclineSpaceInvitation;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;

public sealed record DeclineSpaceInvitationCommand(string Token) : IRequest<InvitationActionResponse>, ITransactionalRequest;

public sealed class DeclineSpaceInvitationCommandValidator : AbstractValidator<DeclineSpaceInvitationCommand>
{
    public DeclineSpaceInvitationCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
    }
}

internal sealed class DeclineSpaceInvitationCommandHandler : IRequestHandler<DeclineSpaceInvitationCommand, InvitationActionResponse>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;

    public DeclineSpaceInvitationCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<InvitationActionResponse> Handle(DeclineSpaceInvitationCommand request, CancellationToken cancellationToken)
    {
        var user = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        var utcNow = _dateTimeProvider.UtcNow;
        var tokenHash = _tokenHasher.Hash(request.Token);

        var invitation = await _dbContext.SpaceInvitations
            .Where(item => item.TokenHash == tokenHash)
            .OrderByDescending(item => item.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (invitation is null || !invitation.IsPending(utcNow))
        {
            throw new UnauthorizedAppException("Invalid or expired invitation.");
        }

        if (!string.Equals(invitation.Email, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            throw new ForbiddenAppException("This invitation was sent to a different email address.");
        }

        invitation.Decline();
        return new InvitationActionResponse("Invitation declined.");
    }
}
