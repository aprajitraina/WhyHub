namespace WhyHub.Application.Audit.Queries.ListAuditEvents;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Audit.Dtos;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Common.Models;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record ListAuditEventsQuery(Guid SpaceId, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<AuditEventDto>>;

public sealed class ListAuditEventsQueryValidator : AbstractValidator<ListAuditEventsQuery>
{
    public ListAuditEventsQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class ListAuditEventsQueryHandler : IRequestHandler<ListAuditEventsQuery, PagedResult<AuditEventDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public ListAuditEventsQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<PagedResult<AuditEventDto>> Handle(
        ListAuditEventsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.AuditRead,
            cancellationToken);

        var query = _dbContext.AuditEvents
            .AsNoTracking()
            .Where(item => item.SpaceId == request.SpaceId)
            .OrderByDescending(item => item.OccurredAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(item => new AuditEventDto(
                item.Id,
                item.SpaceId,
                item.ActorId,
                item.Action,
                item.ResourceType,
                item.ResourceId,
                item.ContentHash,
                item.ChainTxId,
                item.ChainBlockHash,
                item.MetadataJson,
                item.OccurredAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditEventDto>(items, totalCount, request.Page, request.PageSize);
    }
}
