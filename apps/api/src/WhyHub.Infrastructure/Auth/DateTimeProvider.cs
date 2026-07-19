namespace WhyHub.Infrastructure.Auth;

using WhyHub.Application.Common.Interfaces;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
