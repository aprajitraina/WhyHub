namespace WhyHub.Application.Spaces.Queries.ListMySpaces;

using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;

public sealed record ListMySpacesQuery : IRequest<IReadOnlyList<SpaceSummaryDto>>;

internal sealed class ListMySpacesQueryHandler : IRequestHandler<ListMySpacesQuery, IReadOnlyList<SpaceSummaryDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ListMySpacesQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<SpaceSummaryDto>> Handle(ListMySpacesQuery request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);

        var spaces = await (
            from member in _dbContext.SpaceMembers
            join space in _dbContext.Spaces on member.SpaceId equals space.Id
            where member.UserId == userId
            orderby space.UpdatedAt descending
            select new { space, member.Role })
            .ToListAsync(cancellationToken);

        return spaces
            .Select(item => SpaceMapper.ToSummary(item.space, item.Role))
            .ToList();
    }
}
