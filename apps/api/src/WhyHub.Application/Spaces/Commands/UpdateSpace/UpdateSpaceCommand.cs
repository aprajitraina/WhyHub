namespace WhyHub.Application.Spaces.Commands.UpdateSpace;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record UpdateSpaceCommand(Guid SpaceId, string Name, string? Description) : IRequest<SpaceDetailDto>, ITransactionalRequest;

public sealed class UpdateSpaceCommandValidator : AbstractValidator<UpdateSpaceCommand>
{
    public UpdateSpaceCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(Space.MaxNameLength);
        RuleFor(x => x.Description).MaximumLength(Space.MaxDescriptionLength);
    }
}

internal sealed class UpdateSpaceCommandHandler : IRequestHandler<UpdateSpaceCommand, SpaceDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;

    public UpdateSpaceCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
    }

    public async Task<SpaceDetailDto> Handle(UpdateSpaceCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(request.SpaceId, userId, SpacePermission.SpaceSettingsWrite, cancellationToken);

        var space = await SpaceGuard.GetSpaceAsync(_dbContext, request.SpaceId, cancellationToken);
        var slug = await SpaceSlugGenerator.CreateUniqueSlugAsync(
            _dbContext,
            request.Name,
            space.Id,
            cancellationToken);

        space.Rename(request.Name, slug);
        space.UpdateDescription(request.Description);

        var membership = await _authorizationService.GetMembershipAsync(request.SpaceId, userId, cancellationToken);
        return SpaceMapper.ToDetail(space, membership!.Role);
    }
}
