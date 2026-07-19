namespace WhyHub.Application.Spaces.Commands.UpdateSpaceMemberRole;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record UpdateSpaceMemberRoleCommand(Guid SpaceId, Guid MemberUserId, string Role) : IRequest, ITransactionalRequest;

public sealed class UpdateSpaceMemberRoleCommandValidator : AbstractValidator<UpdateSpaceMemberRoleCommand>
{
    public UpdateSpaceMemberRoleCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.MemberUserId).NotEmpty();
        RuleFor(x => x.Role).Must(role => Enum.TryParse<SpaceRole>(role, true, out var parsed)
            && parsed is SpaceRole.Admin or SpaceRole.Member or SpaceRole.Guest);
    }
}

internal sealed class UpdateSpaceMemberRoleCommandHandler : IRequestHandler<UpdateSpaceMemberRoleCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public UpdateSpaceMemberRoleCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task Handle(UpdateSpaceMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.SpaceMembersRole,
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
            throw new ConflictAppException("Use ownership transfer to change the owner role.");
        }

        member.ChangeRole(Enum.Parse<SpaceRole>(request.Role, true));
    }
}
