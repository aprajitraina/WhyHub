namespace WhyHub.Application.Common.Exceptions;

public sealed class UnauthorizedAppException : ApplicationException
{
    public UnauthorizedAppException(string message)
        : base(message)
    {
    }

    public override string ErrorCode => "unauthorized";

    public override int StatusCode => 401;
}
