namespace WhyHub.Api.Infrastructure;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WhyHub.Application.Common.Exceptions;

public sealed class ApplicationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ApplicationException appException)
        {
            return false;
        }

        var problemDetails = new ProblemDetails
        {
            Status = appException.StatusCode,
            Title = appException.ErrorCode,
            Detail = appException.Message,
            Instance = httpContext.Request.Path,
            Type = $"https://whyhub.dev/errors/{appException.ErrorCode}",
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = appException.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
