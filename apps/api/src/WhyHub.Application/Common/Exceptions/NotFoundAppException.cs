namespace WhyHub.Application.Common.Exceptions;

public sealed class NotFoundAppException : ApplicationException
{
    public NotFoundAppException(string message)
        : base(message)
    {
    }

    public override string ErrorCode => "not-found";

    public override int StatusCode => 404;
}
