namespace WhyHub.Application.Spaces.Commands.CreateSpace;

using FluentValidation;
using MediatR;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record CreateSpaceCommand(string Name, string? Description) : IRequest<SpaceDetailDto>, ITransactionalRequest;

public sealed class CreateSpaceCommandValidator : AbstractValidator<CreateSpaceCommand>
{
    public CreateSpaceCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(Space.MaxNameLength);
        RuleFor(x => x.Description).MaximumLength(Space.MaxDescriptionLength);
    }
}

internal sealed class CreateSpaceCommandHandler : IRequestHandler<CreateSpaceCommand, SpaceDetailDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public CreateSpaceCommandHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<SpaceDetailDto> Handle(CreateSpaceCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        var slug = await SpaceSlugGenerator.CreateUniqueSlugAsync(_dbContext, request.Name, cancellationToken: cancellationToken);

        var space = Space.Create(Guid.NewGuid(), userId, request.Name, slug, request.Description);
        var membership = SpaceMember.Create(Guid.NewGuid(), space.Id, userId, SpaceRole.Owner);

        _dbContext.Spaces.Add(space);
        _dbContext.SpaceMembers.Add(membership);

        return SpaceMapper.ToDetail(space, SpaceRole.Owner);
    }
}
