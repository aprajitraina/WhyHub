namespace WhyHub.Application.Spaces.Queries.ListSpaceInvitations;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListSpaceInvitationsQuery(Guid SpaceId) : IRequest<IReadOnlyList<SpaceInvitationDto>>;

public sealed class ListSpaceInvitationsQueryValidator : AbstractValidator<ListSpaceInvitationsQuery>
{
    public ListSpaceInvitationsQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class ListSpaceInvitationsQueryHandler : IRequestHandler<ListSpaceInvitationsQuery, IReadOnlyList<SpaceInvitationDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListSpaceInvitationsQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<SpaceInvitationDto>> Handle(ListSpaceInvitationsQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.SpaceMembersInvite,
            cancellationToken);

        return await _dbContext.SpaceInvitations
            .Where(invitation => invitation.SpaceId == request.SpaceId)
            .OrderByDescending(invitation => invitation.CreatedAt)
            .Select(invitation => new SpaceInvitationDto(
                invitation.Id,
                invitation.Email,
                invitation.Role,
                invitation.Status,
                invitation.ExpiresAt,
                invitation.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
