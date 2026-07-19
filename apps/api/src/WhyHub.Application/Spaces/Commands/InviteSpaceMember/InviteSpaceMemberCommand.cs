namespace WhyHub.Application.Spaces.Commands.InviteSpaceMember;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WhyHub.Application.Audit.Common;
using WhyHub.Application.Auth.Common;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Notifications.Common;
using WhyHub.Application.Spaces.Common;
using WhyHub.Application.Spaces.Dtos;
using WhyHub.Application.Users.Common;
using WhyHub.Domain.Spaces;

public sealed record InviteSpaceMemberCommand(Guid SpaceId, string Email, string Role) : IRequest<SpaceInvitationDto>, ITransactionalRequest;

public sealed class InviteSpaceMemberCommandValidator : AbstractValidator<InviteSpaceMemberCommand>
{
    public InviteSpaceMemberCommandValidator()
    {
        RuleFor(x => x.SpaceId).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Role).Must(role => Enum.TryParse<SpaceRole>(role, true, out var parsed)
            && parsed is SpaceRole.Admin or SpaceRole.Member or SpaceRole.Guest);
    }
}

internal sealed class InviteSpaceMemberCommandHandler : IRequestHandler<InviteSpaceMemberCommand, SpaceInvitationDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISpaceAuthorizationService _authorizationService;
    private readonly ISecureTokenGenerator _tokenGenerator;
    private readonly ITokenHasher _tokenHasher;
    private readonly IEmailSender _emailSender;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly AuthSettings _authSettings;
    private readonly SpaceSettings _spaceSettings;
    private readonly IAuditRecorder _auditRecorder;
    private readonly INotificationService _notificationService;

    public InviteSpaceMemberCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISpaceAuthorizationService authorizationService,
        ISecureTokenGenerator tokenGenerator,
        ITokenHasher tokenHasher,
        IEmailSender emailSender,
        IDateTimeProvider dateTimeProvider,
        IOptions<AuthSettings> authSettings,
        IOptions<SpaceSettings> spaceSettings,
        IAuditRecorder auditRecorder,
        INotificationService notificationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _authorizationService = authorizationService;
        _tokenGenerator = tokenGenerator;
        _tokenHasher = tokenHasher;
        _emailSender = emailSender;
        _dateTimeProvider = dateTimeProvider;
        _authSettings = authSettings.Value;
        _spaceSettings = spaceSettings.Value;
        _auditRecorder = auditRecorder;
        _notificationService = notificationService;
    }

    public async Task<SpaceInvitationDto> Handle(InviteSpaceMemberCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);
        await _authorizationService.RequirePermissionAsync(
            request.SpaceId,
            userId,
            SpacePermission.SpaceMembersInvite,
            cancellationToken);

        var space = await SpaceGuard.GetSpaceAsync(_dbContext, request.SpaceId, cancellationToken);
        var inviter = await CurrentUserGuard.GetCurrentUserAsync(_dbContext, _currentUserService, cancellationToken);
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var role = Enum.Parse<SpaceRole>(request.Role, true);
        var utcNow = _dateTimeProvider.UtcNow;

        var existingMember = await (
            from member in _dbContext.SpaceMembers
            join user in _dbContext.Users on member.UserId equals user.Id
            where member.SpaceId == request.SpaceId && user.Email == normalizedEmail
            select member)
            .AnyAsync(cancellationToken);

        if (existingMember)
        {
            throw new ConflictAppException("This user is already a member of the space.");
        }

        var pendingInvite = await _dbContext.SpaceInvitations.AnyAsync(
            invitation => invitation.SpaceId == request.SpaceId
                && invitation.Email == normalizedEmail
                && invitation.Status == InvitationStatus.Pending
                && invitation.ExpiresAt > utcNow,
            cancellationToken);

        if (pendingInvite)
        {
            throw new ConflictAppException("A pending invitation already exists for this email.");
        }

        var rawToken = _tokenGenerator.GenerateSecurityToken();
        var invitation = SpaceInvitation.Create(
            Guid.NewGuid(),
            request.SpaceId,
            userId,
            normalizedEmail,
            role,
            _tokenHasher.Hash(rawToken),
            utcNow.AddDays(_spaceSettings.InvitationExpiryDays));

        _dbContext.SpaceInvitations.Add(invitation);

        var invitationUrl =
            $"{_authSettings.AppBaseUrl}/invitations/accept?token={Uri.EscapeDataString(rawToken)}";
        await _emailSender.SendSpaceInvitationAsync(normalizedEmail, invitationUrl, space.Name, cancellationToken);

        var invitedUser = await _dbContext.Users.FirstOrDefaultAsync(
            user => user.Email == normalizedEmail && user.DeletedAt == null,
            cancellationToken);

        if (invitedUser is not null)
        {
            await _notificationService.NotifyAsync(
                invitedUser.Id,
                NotificationTypes.SpaceInvitation,
                $"Invitation to {space.Name}",
                $"{inviter.DisplayName} invited you to join {space.Name}.",
                invitationUrl,
                request.SpaceId,
                AuditResourceTypes.SpaceInvitation,
                invitation.Id,
                sendEmail: false,
                cancellationToken);
        }

        _auditRecorder.Record(
            request.SpaceId,
            userId,
            AuditActions.SpaceMemberInvited,
            AuditResourceTypes.SpaceInvitation,
            invitation.Id,
            new
            {
                email = invitation.Email,
                role = invitation.Role.ToString(),
            });

        return new SpaceInvitationDto(
            invitation.Id,
            invitation.Email,
            invitation.Role,
            invitation.Status,
            invitation.ExpiresAt,
            invitation.CreatedAt);
    }
}
