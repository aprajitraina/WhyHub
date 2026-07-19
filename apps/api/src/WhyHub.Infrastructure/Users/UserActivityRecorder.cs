namespace WhyHub.Infrastructure.Users;

using WhyHub.Application.Common.Interfaces;
using WhyHub.Domain.Users;

public sealed class UserActivityRecorder : IUserActivityRecorder
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UserActivityRecorder(IApplicationDbContext dbContext, IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public void Record(Guid userId, string eventType, string description)
    {
        var activity = UserActivityEvent.Create(
            Guid.NewGuid(),
            userId,
            eventType,
            description,
            _dateTimeProvider.UtcNow);

        _dbContext.UserActivityEvents.Add(activity);
    }
}
