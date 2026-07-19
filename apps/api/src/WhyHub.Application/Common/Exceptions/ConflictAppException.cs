namespace WhyHub.Application.Common.Exceptions;

public sealed class ConflictAppException : ApplicationException
{
    public ConflictAppException(string message)
        : base(message)
    {
    }

    public override string ErrorCode => "conflict";

    public override int StatusCode => 409;
}
