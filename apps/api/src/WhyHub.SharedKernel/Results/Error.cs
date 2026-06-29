namespace WhyHub.SharedKernel.Results;

/// <summary>
/// Represents a domain or application error.
/// </summary>
public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error Validation(string code, string message) => new(code, message);

    public static Error NotFound(string code, string message) => new(code, message);

    public static Error Conflict(string code, string message) => new(code, message);

    public static Error Forbidden(string code, string message) => new(code, message);

    public static Error Failure(string code, string message) => new(code, message);
}
