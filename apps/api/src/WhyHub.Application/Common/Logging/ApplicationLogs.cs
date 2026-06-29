namespace WhyHub.Application.Common.Logging;

using Microsoft.Extensions.Logging;

internal static partial class ApplicationLogs
{
    [LoggerMessage(
        EventId = 1000,
        Level = LogLevel.Information,
        Message = "Handling {RequestName}")]
    public static partial void HandlingRequest(ILogger logger, string requestName);

    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "Handled {RequestName} in {ElapsedMilliseconds}ms")]
    public static partial void HandledRequest(ILogger logger, string requestName, long elapsedMilliseconds);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Error,
        Message = "Request {RequestName} failed after {ElapsedMilliseconds}ms")]
    public static partial void RequestFailed(ILogger logger, Exception exception, string requestName, long elapsedMilliseconds);
}
