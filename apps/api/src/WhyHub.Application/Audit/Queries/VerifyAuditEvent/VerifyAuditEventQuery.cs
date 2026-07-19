namespace WhyHub.Application.Audit.Queries.VerifyAuditEvent;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Explorer.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record VerifyAuditEventQuery(Guid SpaceId, Guid AuditEventId) : IRequest<BlockchainVerifyResultDto>;

public sealed class VerifyAuditEventQueryValidator : AbstractValidator<VerifyAuditEventQuery>
{
    public VerifyAuditEventQueryValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.AuditEventId).NotEmpty();
    }
}

internal sealed class VerifyAuditEventQueryHandler : IRequestHandler<VerifyAuditEventQuery, BlockchainVerifyResultDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly IBlockchainClient _blockchainClient;

    public VerifyAuditEventQueryHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        IBlockchainClient blockchainClient)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _blockchainClient = blockchainClient;
    }

    public async Task<BlockchainVerifyResultDto> Handle(
        VerifyAuditEventQuery request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.AuditRead,
            cancellationToken);

        var auditEvent = await _dbContext.AuditEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == request.AuditEventId && item.SpaceId == request.SpaceId,
                cancellationToken);

        if (auditEvent is null)
        {
            throw new NotFoundAppException("Audit event was not found.");
        }

        var verification = await _blockchainClient.VerifyContentHashAsync(
            auditEvent.ContentHash,
            cancellationToken);

        return new BlockchainVerifyResultDto(
            verification.Valid,
            verification.TxId,
            verification.BlockHash,
            verification.Signature);
    }
}
