namespace WhyHub.Application.Common.Exceptions;

public sealed class ForbiddenAppException : ApplicationException
{
    public ForbiddenAppException(string message, string errorCode = "forbidden")
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public override string ErrorCode { get; }

    public override int StatusCode => 403;
}
