namespace WhyHub.Application.Spaces.Commands.AcceptSpaceInvitation;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record AcceptSpaceInvitationCommand(string Token) : IRequest<InvitationActionResponse>, ITransactionalRequest;

public sealed class AcceptSpaceInvitationCommandValidator : AbstractValidator<AcceptSpaceInvitationCommand>
{
    public AcceptSpaceInvitationCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
    }
}

internal sealed class AcceptSpaceInvitationCommandHandler : IRequestHandler<AcceptSpaceInvitationCommand, InvitationActionResponse>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ITokenHasher _tokenHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IAuditRecorder _auditRecorder;

    public AcceptSpaceInvitationCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ITokenHasher tokenHasher,
        IDateTimeProvider dateTimeProvider,
        IAuditRecorder auditRecorder)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _tokenHasher = tokenHasher;
        _dateTimeProvider = dateTimeProvider;
        _auditRecorder = auditRecorder;
    }

    public async Task<InvitationActionResponse> Handle(AcceptSpaceInvitationCommand request, CancellationToken cancellationToken)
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

        var alreadyMember = await _dbContext.SpaceMembers.AnyAsync(
            member => member.SpaceId == invitation.SpaceId && member.UserId == user.Id,
            cancellationToken);

        if (alreadyMember)
        {
            invitation.Accept();
            return new InvitationActionResponse("You are already a member of this space.");
        }

        invitation.Accept();
        _dbContext.SpaceMembers.Add(
            SpaceMember.Create(Guid.NewGuid(), invitation.SpaceId, user.Id, invitation.Role));

        _auditRecorder.Record(
            invitation.SpaceId,
            user.Id,
            AuditActions.SpaceMemberJoined,
            AuditResourceTypes.SpaceMember,
            user.Id,
            new
            {
                email = user.Email,
                role = invitation.Role.ToString(),
                invitationId = invitation.Id,
            });

        return new InvitationActionResponse("Invitation accepted.");
    }
}
