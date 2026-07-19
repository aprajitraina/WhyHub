namespace WhyHub.Application.Common.Interfaces;

public interface IUserActivityRecorder
{
    void Record(Guid userId, string eventType, string description);
}
