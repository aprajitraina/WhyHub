namespace WhyHub.Application.Spaces.Queries.ListSpaceMembers;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListSpaceMembersQuery(Guid SpaceId) : IRequest<IReadOnlyList<SpaceMemberDto>>;

public sealed class ListSpaceMembersQueryValidator : AbstractValidator<ListSpaceMembersQuery>
{
    public ListSpaceMembersQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
    }
}

internal sealed class ListSpaceMembersQueryHandler : IRequestHandler<ListSpaceMembersQuery, IReadOnlyList<SpaceMemberDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListSpaceMembersQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<IReadOnlyList<SpaceMemberDto>> Handle(ListSpaceMembersQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(request.SpaceId, userId, SpacePermission.ContentRead, cancellationToken);

        return await (
            from member in _dbContext.SpaceMembers
            join user in _dbContext.Users on member.UserId equals user.Id
            where member.SpaceId == request.SpaceId
            orderby member.JoinedAt
            select new SpaceMemberDto(user.Id, user.Email, user.DisplayName, member.Role, member.JoinedAt))
            .ToListAsync(cancellationToken);
    }
}
