namespace WhyHub.Application.Common.Interfaces;

public interface IAuditRecorder
{
    void Record(
        Guid spaceId,
        Guid actorId,
        string action,
        string resourceType,
        Guid resourceId,
        object metadata);
}
