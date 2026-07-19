namespace WhyHub.Application.Spaces.Commands.RemoveSpaceMember;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record RemoveSpaceMemberCommand(Guid SpaceId, Guid MemberUserId) : IRequest, ITransactionalRequest;

public sealed class RemoveSpaceMemberCommandValidator : AbstractValidator<RemoveSpaceMemberCommand>
{
    public RemoveSpaceMemberCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.MemberUserId).NotEmpty();
    }
}

internal sealed class RemoveSpaceMemberCommandHandler : IRequestHandler<RemoveSpaceMemberCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IAuditRecorder _auditRecorder;

    public RemoveSpaceMemberCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IAuditRecorder auditRecorder)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _auditRecorder = auditRecorder;
    }

    public async Task Handle(RemoveSpaceMemberCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.SpaceMembersRemove,
            cancellationToken);

        var member = await _dbContext.SpaceMembers
            .FirstOrDefaultAsync(
                item => item.SpaceId == request.SpaceId && item.UserId == request.MemberUserId,
                cancellationToken);

        if (member is null)
        {
            throw new NotFoundAppException("Member was not found.");
        }

        if (member.Role == SpaceRole.Owner)
        {
            throw new ConflictAppException("The space owner cannot be removed. Transfer ownership first.");
        }

        _dbContext.SpaceMembers.Remove(member);

        _auditRecorder.Record(
            request.SpaceId,
            userId,
            AuditActions.SpaceMemberRemoved,
            AuditResourceTypes.SpaceMember,
            member.UserId,
            new
            {
                removedUserId = member.UserId,
                role = member.Role.ToString(),
            });
    }
}
