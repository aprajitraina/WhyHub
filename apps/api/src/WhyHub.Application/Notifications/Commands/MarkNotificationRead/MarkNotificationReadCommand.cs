namespace WhyHub.Application.Notifications.Commands.MarkNotificationRead;

using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WhyHub.Application.Common.Exceptions;
using WhyHub.Application.Common.Interfaces;
using WhyHub.Application.Users.Common;

public sealed record MarkNotificationReadCommand(Guid NotificationId) : IRequest, ITransactionalRequest;

public sealed class MarkNotificationReadCommandValidator : AbstractValidator<MarkNotificationReadCommand>
{
    public MarkNotificationReadCommandValidator()
    {
        RuleFor(x => x.NotificationId).NotEmpty();
    }
}

internal sealed class MarkNotificationReadCommandHandler : IRequestHandler<MarkNotificationReadCommand>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public MarkNotificationReadCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserGuard.RequireUserId(_currentUserService);

        var notification = await _dbContext.Notifications.FirstOrDefaultAsync(
            item => item.Id == request.NotificationId && item.UserId == userId,
            cancellationToken);

        if (notification is null)
        {
            throw new NotFoundAppException("Notification was not found.");
        }

        if (notification.ReadAt is null)
        {
            notification.MarkRead(_dateTimeProvider.UtcNow);
        }
    }
}
