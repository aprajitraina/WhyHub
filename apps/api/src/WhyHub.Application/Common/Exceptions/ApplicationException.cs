namespace WhyHub.Application.Common.Exceptions;

public abstract class ApplicationException : Exception
{
    protected ApplicationException(string message)
        : base(message)
    {
    }

    public abstract string ErrorCode { get; }

    public abstract int StatusCode { get; }
}
